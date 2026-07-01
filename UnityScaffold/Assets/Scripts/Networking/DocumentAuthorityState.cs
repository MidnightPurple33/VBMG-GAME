using System;
using UnityEngine;

namespace Vbmg.InSet.Networking
{
    [Serializable]
    public sealed class DocumentAuthorityState
    {
        public string DocumentId;
        public string HolderClientId;
        public Vector3 Position;
        public Quaternion Rotation;
        public bool Archived;
        public long Revision;
    }
}
