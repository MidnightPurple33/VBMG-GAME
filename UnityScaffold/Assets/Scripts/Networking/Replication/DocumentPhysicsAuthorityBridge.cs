using System;
using System.Collections.Generic;

namespace Vbmg.InSet.Networking.Replication
{
    public sealed class DocumentPhysicsAuthorityBridge
    {
        readonly Dictionary<string, NetworkedDocumentTransformState> transforms = new Dictionary<string, NetworkedDocumentTransformState>();

        public bool TryApplyHostSnapshot(NetworkedDocumentTransformState snapshot)
        {
            if (snapshot == null || string.IsNullOrWhiteSpace(snapshot.DocumentId))
                return false;

            if (transforms.TryGetValue(snapshot.DocumentId, out var current) && snapshot.Sequence <= current.Sequence)
                return false;

            transforms[snapshot.DocumentId] = snapshot;
            return true;
        }

        public NetworkedDocumentTransformState GetSnapshot(string documentId)
        {
            if (!transforms.TryGetValue(documentId, out var snapshot))
                throw new InvalidOperationException("Document transform is not registered: " + documentId);
            return snapshot;
        }
    }
}
