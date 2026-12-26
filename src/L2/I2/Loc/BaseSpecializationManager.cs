// PORTED_CLASS: I2.Loc.BaseSpecializationManager
using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace I2.Loc
{
    public class BaseSpecializationManager
    {
        public string[] mSpecializations;
        public Dictionary<string, string> mSpecializationsFallbacks;

        // PORTED_RVA: 0x8c69abc
        public virtual void InitializeSpecializations()
        {
            mSpecializations = new string[]
            {
                "Any",
                "PC",
                "Touch",
                "Controller",
                "VR",
                "XBox",
                "PS4",
                "PS5",
                "OculusVR",
                "ViveVR",
                "GearVR",
                "Android",
                "IOS",
                "Switch",
            };
            mSpecializationsFallbacks = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "XBox", "Controller" },
                { "PS4", "Controller" },
                { "OculusVR", "VR" },
                { "ViveVR", "VR" },
                { "GearVR", "VR" },
                { "Android", "Touch" },
                { "IOS", "Touch" },
            };
        }

        // PORTED_RVA: 0x8c69f80
        public virtual string GetCurrentSpecialization()
        {
            if (mSpecializations == null)
            {
                InitializeSpecializations();
            }
            return "Android";
        }

        // PORTED_RVA: 0x8c69fdc
        private bool IsTouchInputSupported()
        {
            return Touchscreen.current != null;
        }

        // PORTED_RVA: 0x8c6a06c
        public virtual string GetFallbackSpecialization(string specialization)
        {
            if (mSpecializationsFallbacks == null)
            {
                InitializeSpecializations();
            }
            if (mSpecializationsFallbacks.TryGetValue(specialization, out string value))
            {
                return value;
            }
            return "Any";
        }

        // PORTED_RVA: 0x8c6a114
        public BaseSpecializationManager()
        {
        }
    }
}
