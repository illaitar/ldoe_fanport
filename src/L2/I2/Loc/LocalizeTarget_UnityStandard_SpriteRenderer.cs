// PORTED_CLASS: I2.Loc.LocalizeTarget_UnityStandard_SpriteRenderer

using UnityEngine;

namespace I2.Loc
{
    public class LocalizeTarget_UnityStandard_SpriteRenderer : LocalizeTarget<SpriteRenderer>
    {
        // PORTED_RVA: 0x8c8f928
        static LocalizeTarget_UnityStandard_SpriteRenderer()
        {
            AutoRegister();
        }

        // PORTED_RVA: 0x8c8f92c
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<SpriteRenderer, LocalizeTarget_UnityStandard_SpriteRenderer>
            {
                Name = "SpriteRenderer",
                Priority = 100
            });
        }

        // PORTED_RVA: 0x8c8f9f0
        public override eTermType GetPrimaryTermType(Localize cmp)
        {
            return eTermType.Sprite;
        }

        // PORTED_RVA: 0x8c8f9f8
        public override eTermType GetSecondaryTermType(Localize cmp)
        {
            return eTermType.Text;
        }

        // PORTED_RVA: 0x8c8fa00
        public override bool CanUseSecondaryTerm()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8fa08
        public override bool AllowMainTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8fa10
        public override bool AllowSecondTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8fa18
        public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
        {
            Sprite sprite = mTarget.sprite;
            primaryTerm = (sprite != null) ? sprite.name : string.Empty;
            secondaryTerm = null;
        }

        // PORTED_RVA: 0x8c8faec
        public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
        {
            Sprite oldSprite = mTarget.sprite;
            if (oldSprite == null || oldSprite.name != mainTranslation)
            {
                mTarget.sprite = cmp.FindTranslatedObject<Sprite>(mainTranslation);
            }
        }

        // PORTED_RVA: 0x8c8fbe8
        public LocalizeTarget_UnityStandard_SpriteRenderer()
        {
        }
    }
}
