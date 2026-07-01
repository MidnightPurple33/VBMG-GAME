using System;

namespace Vbmg.InSet.Networking.Replication
{
    [Serializable]
    public sealed class NetworkedDocumentTransformState
    {
        public string DocumentId = "doc";
        public string OwnerClientId = "host";
        public long Sequence;
        public float PositionX;
        public float PositionY;
        public float PositionZ;
        public float RotationX;
        public float RotationY;
        public float RotationZ;
        public float RotationW = 1f;
        public bool IsSleeping;
    }
}
