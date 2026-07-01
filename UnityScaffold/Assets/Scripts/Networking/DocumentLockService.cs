using System.Collections.Generic;

namespace Vbmg.InSet.Networking
{
    public sealed class DocumentLockService
    {
        readonly Dictionary<string,string> holderByDocument = new();
        public bool TryAcquire(string documentId,string clientId)
        {
            if(string.IsNullOrWhiteSpace(documentId)||string.IsNullOrWhiteSpace(clientId)) return false;
            if(holderByDocument.TryGetValue(documentId,out var holder) && holder != clientId) return false;
            holderByDocument[documentId]=clientId; return true;
        }
        public void Release(string documentId,string clientId){ if(holderByDocument.TryGetValue(documentId,out var holder)&&holder==clientId) holderByDocument.Remove(documentId); }
        public string GetHolder(string documentId)=>holderByDocument.TryGetValue(documentId,out var holder)?holder:null;
    }
}
