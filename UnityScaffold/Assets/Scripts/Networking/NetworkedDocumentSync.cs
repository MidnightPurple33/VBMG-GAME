using System;
using System.Collections.Generic;

namespace Vbmg.InSet.Networking
{
    public sealed class NetworkedDocumentSync
    {
        readonly Dictionary<string, DocumentAuthorityState> documents = new Dictionary<string, DocumentAuthorityState>();

        public bool TryRegister(string documentId, string ownerClientId)
        {
            if (string.IsNullOrWhiteSpace(documentId))
                return false;
            if (documents.ContainsKey(documentId))
                return false;

            documents.Add(documentId, new DocumentAuthorityState
            {
                DocumentId = documentId,
                OwnerClientId = string.IsNullOrWhiteSpace(ownerClientId) ? "host" : ownerClientId,
                IsLocked = false,
                LastSequence = 0
            });
            return true;
        }

        public bool TryRequestOwnership(string documentId, string clientId, long sequence)
        {
            if (!documents.TryGetValue(documentId, out var state))
                return false;
            if (state.IsLocked && state.OwnerClientId != clientId)
                return false;
            if (sequence <= state.LastSequence)
                return false;

            state.OwnerClientId = clientId;
            state.IsLocked = true;
            state.LastSequence = sequence;
            return true;
        }

        public bool TryReleaseOwnership(string documentId, string clientId, long sequence)
        {
            if (!documents.TryGetValue(documentId, out var state))
                return false;
            if (state.OwnerClientId != clientId)
                return false;
            if (sequence <= state.LastSequence)
                return false;

            state.IsLocked = false;
            state.LastSequence = sequence;
            return true;
        }

        public DocumentAuthorityState GetState(string documentId)
        {
            if (!documents.TryGetValue(documentId, out var state))
                throw new InvalidOperationException("Document is not registered: " + documentId);
            return state;
        }
    }
}
