// PORTED_CLASS: I2.Loc.LocalizeTarget_UnityUI_RawImage

using UnityEngine;
using UnityEngine.UI;

namespace I2.Loc
{
    public class LocalizeTarget_UnityUI_RawImage : LocalizeTarget<RawImage>
    {
        // PORTED_RVA: 0x8c9088c
        static LocalizeTarget_UnityUI_RawImage()
        {
            AutoRegister();
        }

        // PORTED_RVA: 0x8c90890
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<RawImage, LocalizeTarget_UnityUI_RawImage>
            {
                Name = "RawImage",
                Priority = 100
            });
        }

        // PORTED_RVA: 0x8c90954
        public override eTermType GetPrimaryTermType(Localize cmp)
        {
            return eTermType.Texture;
        }

        // PORTED_RVA: 0x8c9095c
        public override eTermType GetSecondaryTermType(Localize cmp)
        {
            return eTermType.Text;
        }

        // PORTED_RVA: 0x8c90964
        public override bool CanUseSecondaryTerm()
        {
            return false;
        }

        // PORTED_RVA: 0x8c9096c
        public override bool AllowMainTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c90974
        public override bool AllowSecondTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c9097c
        public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
        {
            primaryTerm = mTarget.mainTexture ? mTarget.mainTexture.name : "";
            secondaryTerm = null;
        }

        // PORTED_RVA: 0x8c90a6c
        public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
        {
            Texture oldTexture = mTarget.texture;
            if (oldTexture == null || oldTexture.name != mainTranslation)
            {
                mTarget.texture = cmp.FindTranslatedObject<Texture>(mainTranslation);
            }
        }

        // PORTED_RVA: 0x8c90b5c
        public LocalizeTarget_UnityUI_RawImage()
        {
        }
    }
}
