using System;

namespace Vbmg.InSet.Settings
{
    [Serializable]
    public sealed class AccessibilitySettingsState
    {
        public float UiScale = 1.0f;
        public float SubtitleScale = 1.0f;
        public bool CameraShake = true;
        public bool FlashingLights = true;
        public bool VoiceInputRequired = false;
        public bool SimplifiedPhysics = false;

        public void Normalize()
        {
            UiScale = Clamp(UiScale, 0.75f, 1.75f);
            SubtitleScale = Clamp(SubtitleScale, 0.75f, 2.0f);
        }

        static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
