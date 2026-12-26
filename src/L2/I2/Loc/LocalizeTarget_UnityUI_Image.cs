// PORTED_CLASS: I2.Loc.LocalizeTarget_UnityUI_Image

using UnityEngine;
using UnityEngine.UI;

namespace I2.Loc
{
    public class LocalizeTarget_UnityUI_Image : LocalizeTarget<Image>
    {
        // PORTED_RVA: 0x8c90450
        static LocalizeTarget_UnityUI_Image()
        {
            AutoRegister();
        }

        // PORTED_RVA: 0x8c90454
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<Image, LocalizeTarget_UnityUI_Image>
            {
                Name = "Image",
                Priority = 100
            });
        }

        // PORTED_RVA: 0x8c90518
        public override bool CanUseSecondaryTerm()
        {
            return false;
        }

        // PORTED_RVA: 0x8c90520
        public override bool AllowMainTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c90528
        public override bool AllowSecondTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c90530
        public override eTermType GetPrimaryTermType(Localize cmp)
        {
            return !(mTarget.sprite == null) ? eTermType.Sprite : eTermType.Texture;
        }

        // PORTED_RVA: 0x8c905b0
        public override eTermType GetSecondaryTermType(Localize cmp)
        {
            return eTermType.Text;
        }

        // PORTED_RVA: 0x8c905b8
        public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
        {
            primaryTerm = mTarget.mainTexture ? mTarget.mainTexture.name : "";
            if (mTarget.sprite != null && mTarget.sprite.name != primaryTerm)
            {
                primaryTerm += "." + mTarget.sprite.name;
            }
            secondaryTerm = null;
        }

        // PORTED_RVA: 0x8c90754
        public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
        {
            Sprite oldSprite = mTarget.sprite;
            if (oldSprite == null || oldSprite.name != mainTranslation)
            {
                mTarget.sprite = cmp.FindTranslatedObject<Sprite>(mainTranslation);
            }
        }

        // PORTED_RVA: 0x8c90844
        public LocalizeTarget_UnityUI_Image()
        {
        }
    }
}
