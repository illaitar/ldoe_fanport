// PORTED_CLASS: I2.Loc.LocalizeTargetDesc_CustomText
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;

namespace I2.Loc
{
    public class LocalizeTargetDesc_CustomText : LocalizeTargetDesc<LocalizeTarget_CustomText>
    {
        private static LocalizeTarget_CustomText Instance;

        // PORTED_RVA: 0x44c950c
        public LocalizeTargetDesc_CustomText()
        {
        }

        // PORTED_RVA: 0x44c9d5c
        public override bool CanLocalize(Localize cmp)
        {
            return cmp.GetComponent<CustomText>() != null;
        }

        // PORTED_RVA: 0x44c9de8
        public override ILocalizeTarget CreateTarget(Localize cmp)
        {
            CustomText component = cmp.GetComponent<CustomText>();
            if (component == null)
            {
                return null;
            }

            if (Instance == null)
            {
                Instance = ScriptableObject.CreateInstance<LocalizeTarget_CustomText>();
            }

            Instance.mTarget = component;
            return Instance;
        }
    }
}
