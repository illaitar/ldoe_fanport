// PORTED_CLASS: I2.Loc.LocalizeTarget_TextMeshPro_UGUI

using System;
using TMPro;
using UnityEngine;

namespace I2.Loc
{
    public class LocalizeTarget_TextMeshPro_UGUI : LocalizeTarget<TextMeshProUGUI>
    {
        public TextAlignmentOptions mAlignment_RTL = TextAlignmentOptions.Right;
        public TextAlignmentOptions mAlignment_LTR = TextAlignmentOptions.Left;
        public bool mAlignmentWasRTL;
        public bool mInitializeAlignment = true;

        // PORTED_RVA: 0x8c8e0ac
        static LocalizeTarget_TextMeshPro_UGUI()
        {
            AutoRegister();
        }

        // PORTED_RVA: 0x8c8e0b0
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<TextMeshProUGUI, LocalizeTarget_TextMeshPro_UGUI>
            {
                Name = "TextMeshPro UGUI",
                Priority = 100
            });
        }

        // PORTED_RVA: 0x8c8e174
        public override eTermType GetPrimaryTermType(Localize cmp)
        {
            return eTermType.Text;
        }

        // PORTED_RVA: 0x8c8e17c
        public override eTermType GetSecondaryTermType(Localize cmp)
        {
            return eTermType.TextMeshPFont;
        }

        // PORTED_RVA: 0x8c8e184
        public override bool CanUseSecondaryTerm()
        {
            return true;
        }

        // PORTED_RVA: 0x8c8e18c
        public override bool AllowMainTermToBeRTL()
        {
            return true;
        }

        // PORTED_RVA: 0x8c8e194
        public override bool AllowSecondTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8e19c
        public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
        {
            primaryTerm = mTarget ? mTarget.text : null;
            secondaryTerm = (mTarget.font != null) ? mTarget.font.name : string.Empty;
        }

        // PORTED_RVA: 0x8c8e2ac
        public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
        {
            TMP_FontAsset newFont = cmp.GetSecondaryTranslatedObj<TMP_FontAsset>(ref mainTranslation, ref secondaryTranslation);
            if (newFont != null)
            {
                LocalizeTarget_TextMeshPro_Label.SetFont(mTarget, newFont);
            }
            else
            {
                Material newMat = cmp.GetSecondaryTranslatedObj<Material>(ref mainTranslation, ref secondaryTranslation);
                if (newMat != null && mTarget.fontMaterial != newMat)
                {
                    if (!newMat.name.StartsWith(mTarget.font.name, StringComparison.Ordinal))
                    {
                        newFont = LocalizeTarget_TextMeshPro_Label.GetTMPFontFromMaterial(cmp, secondaryTranslation.EndsWith(newMat.name, StringComparison.Ordinal) ? secondaryTranslation : newMat.name);
                        if (newFont != null)
                        {
                            LocalizeTarget_TextMeshPro_Label.SetFont(mTarget, newFont);
                        }
                    }
                    LocalizeTarget_TextMeshPro_Label.SetMaterial(mTarget, newMat);
                }
            }

            if (mInitializeAlignment)
            {
                mInitializeAlignment = false;
                mAlignmentWasRTL = LocalizationManager.IsRight2Left;
                LocalizeTarget_TextMeshPro_Label.InitAlignment_TMPro(mAlignmentWasRTL, mTarget.alignment, out mAlignment_LTR, out mAlignment_RTL);
            }
            else
            {
                LocalizeTarget_TextMeshPro_Label.InitAlignment_TMPro(mAlignmentWasRTL, mTarget.alignment, out TextAlignmentOptions alignLTR, out TextAlignmentOptions alignRTL);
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
                if (LocalizationManager.IsRight2Left)
                {
                    mainTranslation = I2Utils.ReverseText(mainTranslation);
                }
                mTarget.isRightToLeftText = LocalizationManager.IsRight2Left;
                mTarget.text = mainTranslation;
            }
        }

        // PORTED_RVA: 0x8c8e760
        public LocalizeTarget_TextMeshPro_UGUI()
        {
        }
    }
}
