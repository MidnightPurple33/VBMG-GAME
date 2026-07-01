using NUnit.Framework;
using Vbmg.InSet.Core;
using Vbmg.InSet.Networking;

namespace Vbmg.InSet.Tests
{
    public sealed class Prototype07AuthorityTests
    {
        [Test] public void ValidatorRejectsDuplicateSequence(){var v=new CommandValidator();var c=new NetCommandEnvelope{ClientId="a",Sequence=1};Assert.IsTrue(v.Accept(c,out _));Assert.IsFalse(v.Accept(c,out var reason));Assert.AreEqual("stale-sequence",reason);}
        [Test] public void DocumentLockAllowsSingleHolder(){var s=new DocumentLockService();Assert.IsTrue(s.TryAcquire("doc","a"));Assert.IsFalse(s.TryAcquire("doc","b"));s.Release("doc","a");Assert.IsTrue(s.TryAcquire("doc","b"));}
        [Test] public void ShiftResultUsesAccuracy(){var state=new PrototypeGameState{Processed=10,Correct=9,Errors=1,Postuk=70};var result=ShiftResult.From(state,2,true);Assert.AreEqual("В комплекте",result.Grade);}
    }
}
