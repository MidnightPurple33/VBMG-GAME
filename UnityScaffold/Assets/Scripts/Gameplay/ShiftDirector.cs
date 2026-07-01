using System;
using System.Collections.Generic;
using UnityEngine;
using Vbmg.InSet.Core;
using Vbmg.InSet.Networking;

namespace Vbmg.InSet.Gameplay
{
    public sealed class ShiftDirector : MonoBehaviour
    {
        [SerializeField] ShiftConfig config = new();
        [SerializeField] float postukDrainPerSecond = .28f;
        public PrototypeGameState State { get; private set; } = new();
        public VisitorCase CurrentVisitor { get; private set; }
        public RuleDeck Rules { get; private set; }
        public IncidentDirector Incidents { get; private set; }
        public ShiftPhase Phase { get; private set; } = ShiftPhase.Preparation;
        public int RemainingSeconds { get; private set; }
        public bool Running { get; private set; }
        public event Action<string> Log;
        public event Action StateChanged;
        VisitorCaseFactory factory;
        float timerAccumulator;
        float postukAccumulator;
        float phaseElapsed;
        int frozenRuleSeconds;
        bool temporaryKey;
        int diboSuppressionSeconds;

        readonly List<RuleRuntime> rulePool = new(){
            new(){Id="valid_document",Text="Документ обязан быть действительным",Priority=100},
            new(){Id="complete_set",Text="Посетитель обязан быть в Комплекте",Priority=90},
            new(){Id="key_required",Text="Допуск только На ключе",Priority=80},
            new(){Id="dibo_forbidden",Text="ДИБО запрещён к приёму",Priority=70},
            new(){Id="sotka_required",Text="Сотка обязательна",Priority=60},
            new(){Id="red_forbidden",Text="Красные документы запрещены",Priority=50},
            new(){Id="postuk_required",Text="Объект обязан издавать Постук",Priority=40}
        };

        readonly List<IncidentDefinition> incidentPool = new(){
            new(){Id="lost_key",Title="Пропал главный Ключ",Description="Часть дверей заблокирована",Severity=2,DurationSeconds=40,PostukDamage=12,MoneyDamage=40},
            new(){Id="dibo_vent",Title="ДИБО в вентиляции",Description="Документы меняют свойства",Severity=3,DurationSeconds=35,PostukDamage=20,MoneyDamage=60},
            new(){Id="glass_leak",Title="Утечка Стекломоя",Description="Архив становится опасным",Severity=2,DurationSeconds=45,PostukDamage=10,MoneyDamage=55},
            new(){Id="seven",Title="Протокол Семь",Description="Правила получают новую редакцию",Severity=4,DurationSeconds=30,PostukDamage=25,MoneyDamage=70}
        };

        void Awake(){ StartShift(); }
        void Update(){ if(!Running) return; Tick(Time.deltaTime); }

        public void StartShift()
        {
            State=new PrototypeGameState{Postuk=config.StartingPostuk,Money=config.StartingBudget,Teamwork=50};
            RemainingSeconds=config.DurationSeconds; factory=new VisitorCaseFactory(config.Seed); Rules=new RuleDeck(rulePool,config.Seed); Rules.DrawInitial(3);
            Incidents=new IncidentDirector(incidentPool,config.Seed); Incidents.Started += i=>Publish($"КРИЗИС: {i.Title}. {i.Description}");
            Phase=ShiftPhase.Preparation; Running=true; phaseElapsed=0; SpawnNextVisitor(); Publish("Смена 0.7 началась.");
        }

        public void Tick(float delta)
        {
            timerAccumulator+=delta; postukAccumulator+=postukDrainPerSecond*delta; phaseElapsed+=delta;
            if(timerAccumulator>=1f){ var seconds=(int)timerAccumulator; timerAccumulator-=seconds; RemainingSeconds=Math.Max(0,RemainingSeconds-seconds); frozenRuleSeconds=Math.Max(0,frozenRuleSeconds-seconds); diboSuppressionSeconds=Math.Max(0,diboSuppressionSeconds-seconds); }
            if(postukAccumulator>=1f){ var drain=(int)postukAccumulator; postukAccumulator-=drain; State.Postuk=Math.Max(0,State.Postuk-drain); }
            UpdatePhase();
            if(Phase>=ShiftPhase.Pressure && Incidents.Active==null && State.Processed>0 && State.Processed%5==0) Incidents.TryStart();
            if(RemainingSeconds<=0 || State.Processed>=config.TargetVisitors || State.Postuk<=0) FinishShift();
            StateChanged?.Invoke();
        }

        void UpdatePhase()
        {
            var progress=1f-(RemainingSeconds/(float)Math.Max(1,config.DurationSeconds));
            var next=progress<.12f?ShiftPhase.Preparation:progress<.55f?ShiftPhase.Work:progress<.82f?ShiftPhase.Pressure:ShiftPhase.Crisis;
            if(next==Phase) return; Phase=next; Publish($"Новая фаза: {Phase}");
            if(frozenRuleSeconds<=0 && Phase!=ShiftPhase.Preparation){ var rule=Rules.DrawOne(); if(rule!=null) Publish("Новая редакция: "+rule.Text); }
        }

        public void SubmitDecision(DecisionType decision,string actorId)
        {
            if(!Running||CurrentVisitor==null) return;
            var accepted=Rules.Evaluate(CurrentVisitor,out var violated);
            if(temporaryKey && violated=="key_required") accepted=true;
            if(diboSuppressionSeconds>0 && violated=="dibo_forbidden") accepted=true;
            var expected=accepted?DecisionType.Approve:DecisionType.Deny;
            var correct=decision==expected || decision==DecisionType.PlusMinus;
            State.Processed++; if(correct){State.Correct++;State.Money+=decision==DecisionType.PlusMinus?8:15;State.Teamwork=Math.Min(100,State.Teamwork+3);Publish($"{actorId}: {decision}. Абсолютно верно.");}
            else{State.Errors++;State.Money-=20;State.Postuk=Math.Max(0,State.Postuk-8);State.Teamwork=Math.Max(0,State.Teamwork-7);Publish($"{actorId}: ошибка. Нарушено правило {violated}.");}
            temporaryKey=false; SpawnNextVisitor();
        }

        void SpawnNextVisitor(){ CurrentVisitor=factory.Next(); Publish($"У стойки: {CurrentVisitor.DisplayName}. Дело {CurrentVisitor.DocumentId}."); }
        public void FreezeRules(int seconds){frozenRuleSeconds=Math.Max(frozenRuleSeconds,seconds);Publish("Администратор заморозил редакцию правил.");}
        public void RevealCurrentMismatch(){ Rules.Evaluate(CurrentVisitor,out var id); Publish(string.IsNullOrEmpty(id)?"Комплект подтверждён.":"Нарушение: "+id); }
        public void GrantTemporaryKey(){temporaryKey=true;Publish("Выдан временный мастер-ключ.");}
        public void SuppressDibo(int seconds){diboSuppressionSeconds=Math.Max(diboSuppressionSeconds,seconds);Publish("ДИБО временно подавлен.");}
        public void ResolveIncident(string method){ if(Incidents.Resolve(method,State)) Publish("Инцидент закрыт методом: "+method); }
        public void PulsePostuk(int amount){State.Postuk=Math.Min(120,State.Postuk+amount);Publish("Постук +"+amount);}
        void FinishShift(){ if(!Running)return;Running=false;var result=ShiftResult.From(State,Incidents.ResolvedCount,State.Processed>=config.TargetVisitors);Publish($"Аудит: {result.Grade}. Обработано {result.Processed}, ошибок {result.Errors}.");}
        void Publish(string text){Debug.Log("[VBMG 0.7] "+text);Log?.Invoke(text);}
    }
}
