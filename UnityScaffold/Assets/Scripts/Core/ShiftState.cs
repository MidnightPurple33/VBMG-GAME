using System;
using System.Collections.Generic;
namespace Vbmg.InSet.Core { [Serializable] public sealed class ShiftState { public string Seed=""; public int Postuk=65; public int TeamSet=6; public int Money; public int Errors; public int Correct; public int Processed; public int RuleRevision; public readonly List<string> ActiveRuleIds=new(); public bool IsFailed => Postuk<=0 || TeamSet<=0; } }