using System;

namespace Vbmg.InSet.Networking
{
    [Serializable]
    public sealed class NetCommandEnvelope
    {
        public long Sequence;
        public string ClientId;
        public NetCommandType Type;
        public string TargetId;
        public int IntValue;
        public string StringValue;
        public long ClientTimestampMs;
    }
}
