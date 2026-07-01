using System;

namespace Vbmg.InSet.Prototype10
{
    [Serializable]
    public sealed class PhysicalDocumentPrefabSpec
    {
        public string DocumentId = "passport-komplekt-001";
        public string DisplayName = "Паспорт Комплекта";
        public float Width = 0.21f;
        public float Height = 0.297f;
        public float Thickness = 0.006f;
        public float Mass = 0.08f;
        public bool StartsWet;
        public bool StartsDamaged;

        public bool IsValid(out string reason)
        {
            if (string.IsNullOrWhiteSpace(DocumentId)) { reason = "DocumentId is empty"; return false; }
            if (string.IsNullOrWhiteSpace(DisplayName)) { reason = "DisplayName is empty"; return false; }
            if (Width <= 0f || Height <= 0f || Thickness <= 0f) { reason = "Dimensions must be positive"; return false; }
            if (Mass <= 0f) { reason = "Mass must be positive"; return false; }
            reason = "OK";
            return true;
        }
    }
}
