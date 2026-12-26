// PORTED_CLASS: I2.Loc.LocalizeTarget_UnityStandard_Prefab

using UnityEngine;

namespace I2.Loc
{
    public class LocalizeTarget_UnityStandard_Prefab : LocalizeTarget<GameObject>
    {
        // PORTED_RVA: 0x8c8f3f4
        static LocalizeTarget_UnityStandard_Prefab()
        {
            AutoRegister();
        }

        // PORTED_RVA: 0x8c8f3f8
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Prefab
            {
                Name = "Prefab",
                Priority = 250
            });
        }

        // PORTED_RVA: 0x8c8f4a4
        public override bool IsValid(Localize cmp)
        {
            return true;
        }

        // PORTED_RVA: 0x8c8f4ac
        public override eTermType GetPrimaryTermType(Localize cmp)
        {
            return eTermType.GameObject;
        }

        // PORTED_RVA: 0x8c8f4b4
        public override eTermType GetSecondaryTermType(Localize cmp)
        {
            return eTermType.Text;
        }

        // PORTED_RVA: 0x8c8f4bc
        public override bool CanUseSecondaryTerm()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8f4c4
        public override bool AllowMainTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8f4cc
        public override bool AllowSecondTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8f4d4
        public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
        {
            primaryTerm = cmp.name;
            secondaryTerm = null;
        }

        // PORTED_RVA: 0x8c8f520
        public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
        {
            if (string.IsNullOrEmpty(mainTranslation))
            {
                return;
            }
            if ((bool)mTarget && mTarget.name == mainTranslation)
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

            Transform mNew = InstantiateNewPrefab(cmp, mainTranslation);
            if (mNew == null)
            {
                return;
            }
            mNew.name = objName;

            for (int i = current.childCount - 1; i >= 0; --i)
            {
                Transform child = current.GetChild(i);
                if (child != mNew)
                {
                    Object.Destroy(child.gameObject);
                }
            }
        }

        // PORTED_RVA: 0x8c8f72c
        private Transform InstantiateNewPrefab(Localize cmp, string mainTranslation)
        {
            GameObject newPrefab = cmp.FindTranslatedObject<GameObject>(mainTranslation);
            if (newPrefab == null)
            {
                return null;
            }
            GameObject current = mTarget;
            mTarget = Object.Instantiate(newPrefab);
            if (mTarget == null)
            {
                return null;
            }

            Transform cmpTransform = cmp.transform;
            Transform newTransform = mTarget.transform;
            newTransform.SetParent(cmpTransform);

            Transform bBase = current ? current.transform : cmpTransform;
            newTransform.rotation = bBase.rotation;
            newTransform.position = bBase.position;

            return newTransform;
        }

        // PORTED_RVA: 0x8c8f8e0
        public LocalizeTarget_UnityStandard_Prefab()
        {
        }
    }
}
