using UnityEngine;
using Vbmg.InSet.Player;

namespace Vbmg.InSet.Gameplay
{
    public sealed class PrototypeDocument : CarryableObject
    {
        [SerializeField] string documentId = "passport_set";
        [SerializeField] string ownerId = "visitor";
        [SerializeField] bool valid = true;
        [SerializeField] bool wet;
        [SerializeField] bool damaged;

        public string DocumentId => documentId;
        public string OwnerId => ownerId;
        public bool Valid => valid && !wet && !damaged;
        public bool Wet => wet;
        public bool Damaged => damaged;

        public void Configure(string newDocumentId, string newOwnerId, bool isValid)
        {
            documentId = newDocumentId;
            ownerId = newOwnerId;
            valid = isValid;
            gameObject.name = $"Document_{documentId}_{ownerId}";
        }

        public void SetWet(bool value) => wet = value;
        public void Damage() => damaged = true;
    }
}
