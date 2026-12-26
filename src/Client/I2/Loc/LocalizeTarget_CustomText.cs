// PORTED_CLASS: I2.Loc.LocalizeTarget_CustomText
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using TMPro;
using UnityEngine;

namespace I2.Loc
{
    public class LocalizeTarget_CustomText : LocalizeTarget<CustomText>
    {
        private static bool _registered;
        public TextAlignmentOptions mAlignment_RTL = TextAlignmentOptions.Right;
        public TextAlignmentOptions mAlignment_LTR = TextAlignmentOptions.Left;
        public bool mAlignmentWasRTL;
        public bool mInitializeAlignment = true;

        // PORTED_RVA: 0x44c93fc
        static LocalizeTarget_CustomText()
        {
            AutoRegister();
        }

        // PORTED_RVA: 0x44c9d00
        public LocalizeTarget_CustomText()
        {
        }

        // PORTED_RVA: 0x44c9400
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            if (_registered)
            {
                return;
            }

            _registered = true;
            LocalizationManager.RegisterTarget(new LocalizeTargetDesc_CustomText
            {
                Name = "Custom text",
                Priority = 100
            });
        }

        // PORTED_RVA: 0x44c9554
        public override eTermType GetPrimaryTermType(Localize cmp)
        {
            return eTermType.Text;
        }

        // PORTED_RVA: 0x44c955c
        public override eTermType GetSecondaryTermType(Localize cmp)
        {
            return eTermType.TextMeshPFont;
        }

        // PORTED_RVA: 0x44c9564
        public override bool CanUseSecondaryTerm()
        {
            return true;
        }

        // PORTED_RVA: 0x44c956c
        public override bool AllowMainTermToBeRTL()
        {
            return true;
        }

        // PORTED_RVA: 0x44c9574
        public override bool AllowSecondTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x44c957c
        public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
        {
            primaryTerm = mTarget ? mTarget.text : null;
            secondaryTerm = mTarget.font != null ? mTarget.font.name : string.Empty;
        }

        // PORTED_RVA: 0x44c967c
        public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
        {
            TMP_FontAsset newFont = cmp.GetSecondaryTranslatedObj<TMP_FontAsset>(ref mainTranslation, ref secondaryTranslation);
            if (newFont != null)
            {
                if (mTarget.font != newFont)
                {
                    mTarget.font = newFont;
                }
            }
            else
            {
                Material newMat = cmp.GetSecondaryTranslatedObj<Material>(ref mainTranslation, ref secondaryTranslation);
                if (newMat != null && mTarget.fontMaterial != newMat)
                {
                    if (!newMat.name.StartsWith(mTarget.font.name, StringComparison.Ordinal))
                    {
                        newFont = LocalizeTarget_TextMeshPro_Label.GetTMPFontFromMaterial(
                            cmp,
                            secondaryTranslation.EndsWith(newMat.name, StringComparison.Ordinal) ? secondaryTranslation : newMat.name);
                        if (newFont != null)
                        {
                            mTarget.font = newFont;
                        }
                    }

                    mTarget.fontSharedMaterial = newMat;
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
                    mTarget.isRightToLeftText = LocalizationManager.IsRight2Left;
                    if (LocalizationManager.IsRight2Left)
                    {
                        mainTranslation = I2Utils.ReverseText(mainTranslation);
                    }
                }

                mTarget.text = mainTranslation;
            }
        }
    }
}
