// PORTED_CLASS: I2.Loc.LocalizeTarget_UnityStandard_Child

using UnityEngine;

namespace I2.Loc
{
    public class LocalizeTarget_UnityStandard_Child : LocalizeTarget<GameObject>
    {
        // PORTED_RVA: 0x8c8ebd4
        static LocalizeTarget_UnityStandard_Child()
        {
            AutoRegister();
        }

        // PORTED_RVA: 0x8c8ebd8
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Child
            {
                Name = "Child",
                Priority = 200
            });
        }

        // PORTED_RVA: 0x8c8ec84
        public override bool IsValid(Localize cmp)
        {
            return cmp.transform.childCount > 1;
        }

        // PORTED_RVA: 0x8c8ecb8
        public override eTermType GetPrimaryTermType(Localize cmp)
        {
            return eTermType.GameObject;
        }

        // PORTED_RVA: 0x8c8ecc0
        public override eTermType GetSecondaryTermType(Localize cmp)
        {
            return eTermType.Text;
        }

        // PORTED_RVA: 0x8c8ecc8
        public override bool CanUseSecondaryTerm()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8ecd0
        public override bool AllowMainTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8ecd8
        public override bool AllowSecondTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8ece0
        public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
        {
            primaryTerm = cmp.name;
            secondaryTerm = null;
        }

        // PORTED_RVA: 0x8c8ed2c
        public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
        {
            if (string.IsNullOrEmpty(mainTranslation))
            {
                return;
            }
            Transform current = cmp.transform;
            string objName = mainTranslation;
            int idx = mainTranslation.LastIndexOfAny(LanguageSourceData.CategorySeparators);
            if (idx >= 0)
            {
                objName = objName.Substring(idx + 1);
            }
            for (int i = 0; i < current.childCount; ++i)
            {
                Transform child = current.GetChild(i);
                child.gameObject.SetActive(child.name == objName);
            }
        }

        // PORTED_RVA: 0x8c8ee6c
        public LocalizeTarget_UnityStandard_Child()
        {
        }
    }
}
