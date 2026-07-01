using System;
using System.Collections.Generic;
using Vbmg.InSet.Core;

namespace Vbmg.InSet.Gameplay
{
    public sealed class IncidentDirector
    {
        readonly List<IncidentDefinition> pool;
        readonly DeterministicRandom random;
        public IncidentDefinition Active { get; private set; }
        public int ResolvedCount { get; private set; }
        public event Action<IncidentDefinition> Started;
        public event Action<IncidentDefinition,string> Resolved;

        public IncidentDirector(List<IncidentDefinition> pool,string seed){this.pool=pool;random=new DeterministicRandom(seed+"-incident");}
        public bool TryStart(){ if(Active!=null||pool==null||pool.Count==0) return false; Active=pool[random.Range(0,pool.Count)]; Started?.Invoke(Active); return true; }
        public bool Resolve(string method, PrototypeGameState state)
        {
            if(Active==null) return false;
            if(method=="isolate") state.Money-=System.Math.Max(10,Active.MoneyDamage/2);
            else if(method=="postuk") state.Postuk=System.Math.Min(120,state.Postuk+15);
            else if(method=="nothing") { state.Postuk-=Active.PostukDamage; state.Errors+=1; }
            else return false;
            var old=Active; Active=null; ResolvedCount++; Resolved?.Invoke(old,method); return true;
        }
    }
}
