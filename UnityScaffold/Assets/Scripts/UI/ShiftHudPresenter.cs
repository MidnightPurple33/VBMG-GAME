using System.Text;
using TMPro;
using UnityEngine;
using Vbmg.InSet.Gameplay;

namespace Vbmg.InSet.UI
{
    public sealed class ShiftHudPresenter : MonoBehaviour
    {
        [SerializeField] ShiftDirector director;
        [SerializeField] TMP_Text status;
        [SerializeField] TMP_Text rules;
        [SerializeField] TMP_Text visitor;
        readonly StringBuilder builder=new();
        void Start(){if(director==null)director=FindFirstObjectByType<ShiftDirector>(); if(director!=null)director.StateChanged+=Refresh;Refresh();}
        void OnDestroy(){if(director!=null)director.StateChanged-=Refresh;}
        void Refresh()
        {
            if(director==null)return; var s=director.State;
            if(status!=null)status.text=$"{director.Phase} | {director.RemainingSeconds/60:00}:{director.RemainingSeconds%60:00} | Постук {s.Postuk} | Слаженность {s.Teamwork} | ₽ {s.Money} | Ошибки {s.Errors}";
            if(visitor!=null&&director.CurrentVisitor!=null)visitor.text=$"{director.CurrentVisitor.DisplayName}\n{director.CurrentVisitor.DocumentId}";
            if(rules!=null){builder.Clear();foreach(var r in director.Rules.Active)builder.Append("• ").AppendLine(r.Text);rules.text=builder.ToString();}
        }
    }
}
