// PORTED_CLASS: I2.Loc.LocalizeTarget_UnityStandard_TextMesh

using UnityEngine;

namespace I2.Loc
{
    public class LocalizeTarget_UnityStandard_TextMesh : LocalizeTarget<TextMesh>
    {
        private TextAlignment mAlignment_RTL = TextAlignment.Right;
        private TextAlignment mAlignment_LTR = TextAlignment.Left;
#pragma warning disable 0169
        private bool mAlignmentWasRTL;
#pragma warning restore 0169
        private bool mInitializeAlignment = true;

        // PORTED_RVA: 0x8c8fc30
        static LocalizeTarget_UnityStandard_TextMesh()
        {
            AutoRegister();
        }

        // PORTED_RVA: 0x8c8fc34
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<TextMesh, LocalizeTarget_UnityStandard_TextMesh>
            {
                Name = "TextMesh",
                Priority = 100
            });
        }

        // PORTED_RVA: 0x8c8fcf8
        public override eTermType GetPrimaryTermType(Localize cmp)
        {
            return eTermType.Text;
        }

        // PORTED_RVA: 0x8c8fd00
        public override eTermType GetSecondaryTermType(Localize cmp)
        {
            return eTermType.Font;
        }

        // PORTED_RVA: 0x8c8fd08
        public override bool CanUseSecondaryTerm()
        {
            return true;
        }

        // PORTED_RVA: 0x8c8fd10
        public override bool AllowMainTermToBeRTL()
        {
            return true;
        }

        // PORTED_RVA: 0x8c8fd18
        public override bool AllowSecondTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8fd20
        public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
        {
            primaryTerm = mTarget ? mTarget.text : null;
            secondaryTerm = (string.IsNullOrEmpty(Secondary) && mTarget.font != null) ? mTarget.font.name : null;
        }

        // PORTED_RVA: 0x8c8fe44
        public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
        {
            Font newFont = cmp.GetSecondaryTranslatedObj<Font>(ref mainTranslation, ref secondaryTranslation);
            if (newFont != null && mTarget.font != newFont)
            {
                mTarget.font = newFont;
                mTarget.GetComponentInChildren<MeshRenderer>().material = newFont.material;
            }

            if (mInitializeAlignment)
            {
                mInitializeAlignment = false;
                mAlignment_LTR = mAlignment_RTL = mTarget.alignment;
                if (LocalizationManager.IsRight2Left && mAlignment_RTL == TextAlignment.Right)
                {
                    mAlignment_LTR = TextAlignment.Left;
                }
                if (!LocalizationManager.IsRight2Left && mAlignment_LTR == TextAlignment.Left)
                {
                    mAlignment_RTL = TextAlignment.Right;
                }
            }

            if (mainTranslation != null && mTarget.text != mainTranslation)
            {
                if (cmp.CorrectAlignmentForRTL && mTarget.alignment != TextAlignment.Center)
                {
                    mTarget.alignment = LocalizationManager.IsRight2Left ? mAlignment_RTL : mAlignment_LTR;
                }
                mTarget.font.RequestCharactersInTexture(mainTranslation);
                mTarget.text = mainTranslation;
            }
        }

        // PORTED_RVA: 0x8c900f0
        public LocalizeTarget_UnityStandard_TextMesh()
        {
        }
    }
}
