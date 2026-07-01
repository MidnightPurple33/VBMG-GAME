using System;
using System.Collections.Generic;
using System.Linq;
using Vbmg.InSet.Core;

namespace Vbmg.InSet.Gameplay
{
    public sealed class RuleDeck
    {
        readonly List<RuleRuntime> pool;
        readonly DeterministicRandom random;
        public List<RuleRuntime> Active { get; } = new();

        public RuleDeck(IEnumerable<RuleRuntime> source,string seed)
        {
            pool=source?.ToList() ?? new List<RuleRuntime>();
            random=new DeterministicRandom(seed);
        }
        public void DrawInitial(int count){ Active.Clear(); for(var i=0;i<count && pool.Count>0;i++) DrawOne(); }
        public RuleRuntime DrawOne(){ var candidates=pool.Where(x=>Active.All(a=>a.Id!=x.Id)).ToList(); if(candidates.Count==0) return null; var picked=candidates[random.Range(0,candidates.Count)]; picked.Active=true; Active.Add(picked); return picked; }
        public bool Evaluate(VisitorCase visitor,out string violatedRuleId)
        {
            violatedRuleId=null;
            foreach(var rule in Active.OrderByDescending(x=>x.Priority))
            {
                if(!visitor.Satisfies(rule.Id)){ violatedRuleId=rule.Id; return false; }
            }
            return true;
        }
    }
}
