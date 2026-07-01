using System.Collections.Generic;
using NUnit.Framework;
using Vbmg.InSet.Gameplay;

namespace Vbmg.InSet.Tests
{
    public sealed class Prototype07RuleTests
    {
        [Test] public void InvalidDocumentFailsRule(){var deck=new RuleDeck(new[]{new RuleRuntime{Id="valid_document",Text="valid",Priority=1}},"x");deck.DrawInitial(1);var visitor=new VisitorCase{DocumentValid=false};Assert.IsFalse(deck.Evaluate(visitor,out var violated));Assert.AreEqual("valid_document",violated);}
        [Test] public void IncidentCanBeResolved(){var state=new Vbmg.InSet.Core.PrototypeGameState{Money=100,Postuk=50};var dir=new IncidentDirector(new List<IncidentDefinition>{new(){Id="a",Title="A",MoneyDamage=20}},"x");Assert.IsTrue(dir.TryStart());Assert.IsTrue(dir.Resolve("isolate",state));Assert.AreEqual(90,state.Money);}
    }
}
