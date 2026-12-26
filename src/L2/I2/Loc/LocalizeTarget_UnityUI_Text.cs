// PORTED_CLASS: I2.Loc.LocalizeTarget_UnityUI_Text

using UnityEngine;
using UnityEngine.UI;

namespace I2.Loc
{
    public class LocalizeTarget_UnityUI_Text : LocalizeTarget<Text>
    {
        private TextAnchor mAlignment_RTL = TextAnchor.UpperRight;
        private TextAnchor mAlignment_LTR = TextAnchor.UpperLeft;
        private bool mAlignmentWasRTL;
        private bool mInitializeAlignment = true;

        // PORTED_RVA: 0x8c90ba4
        static LocalizeTarget_UnityUI_Text()
        {
            AutoRegister();
        }

        // PORTED_RVA: 0x8c90ba8
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<Text, LocalizeTarget_UnityUI_Text>
            {
                Name = "Text",
                Priority = 100
            });
        }

        // PORTED_RVA: 0x8c90c6c
        public override eTermType GetPrimaryTermType(Localize cmp)
        {
            return eTermType.Text;
        }

        // PORTED_RVA: 0x8c90c74
        public override eTermType GetSecondaryTermType(Localize cmp)
        {
            return eTermType.Font;
        }

        // PORTED_RVA: 0x8c90c7c
        public override bool CanUseSecondaryTerm()
        {
            return true;
        }

        // PORTED_RVA: 0x8c90c84
        public override bool AllowMainTermToBeRTL()
        {
            return true;
        }

        // PORTED_RVA: 0x8c90c8c
        public override bool AllowSecondTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c90c94
        public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
        {
            primaryTerm = mTarget ? mTarget.text : null;
            secondaryTerm = (mTarget.font != null) ? mTarget.font.name : string.Empty;
        }

        // PORTED_RVA: 0x8c90db4
        public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
        {
            Font newFont = cmp.GetSecondaryTranslatedObj<Font>(ref mainTranslation, ref secondaryTranslation);
            if (newFont != null && newFont != mTarget.font)
            {
                mTarget.font = newFont;
            }

            if (mInitializeAlignment)
            {
                mInitializeAlignment = false;
                mAlignmentWasRTL = LocalizationManager.IsRight2Left;
                InitAlignment(mAlignmentWasRTL, mTarget.alignment, out mAlignment_LTR, out mAlignment_RTL);
            }
            else
            {
                InitAlignment(mAlignmentWasRTL, mTarget.alignment, out TextAnchor alignLTR, out TextAnchor alignRTL);
                if ((mAlignmentWasRTL && mAlignment_RTL != alignRTL) || (!mAlignmentWasRTL && mAlignment_LTR != alignLTR))
                {
                    mAlignment_LTR = alignLTR;
                    mAlignment_RTL = alignRTL;
                }
                mAlignmentWasRTL = LocalizationManager.IsRight2Left;
            }

            if (mainTranslation != null && mTarget.text != mainTranslation)
            {
                if (cmp.CorrectAlignmentForRTL)
                {
                    mTarget.alignment = LocalizationManager.IsRight2Left ? mAlignment_RTL : mAlignment_LTR;
                }
                mTarget.text = mainTranslation;
                mTarget.SetVerticesDirty();
            }
        }

        // PORTED_RVA: 0x8c9105c
        private void InitAlignment(bool isRTL, TextAnchor alignment, out TextAnchor alignLTR, out TextAnchor alignRTL)
        {
            alignLTR = alignRTL = alignment;
            if (isRTL)
            {
                switch (alignment)
                {
                    case TextAnchor.UpperRight: alignLTR = TextAnchor.UpperLeft; break;
                    case TextAnchor.MiddleRight: alignLTR = TextAnchor.MiddleLeft; break;
                    case TextAnchor.LowerRight: alignLTR = TextAnchor.LowerLeft; break;
                    case TextAnchor.UpperLeft: alignLTR = TextAnchor.UpperRight; break;
                    case TextAnchor.MiddleLeft: alignLTR = TextAnchor.MiddleRight; break;
                    case TextAnchor.LowerLeft: alignLTR = TextAnchor.LowerRight; break;
                }
            }
            else
            {
                switch (alignment)
                {
                    case TextAnchor.UpperRight: alignRTL = TextAnchor.UpperLeft; break;
                    case TextAnchor.MiddleRight: alignRTL = TextAnchor.MiddleLeft; break;
                    case TextAnchor.LowerRight: alignRTL = TextAnchor.LowerLeft; break;
                    case TextAnchor.UpperLeft: alignRTL = TextAnchor.UpperRight; break;
                    case TextAnchor.MiddleLeft: alignRTL = TextAnchor.MiddleRight; break;
                    case TextAnchor.LowerLeft: alignRTL = TextAnchor.LowerRight; break;
                }
            }
        }

        // PORTED_RVA: 0x8c91134
        public LocalizeTarget_UnityUI_Text()
        {
        }
    }
}
