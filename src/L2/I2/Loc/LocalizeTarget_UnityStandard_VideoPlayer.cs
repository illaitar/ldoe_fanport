// PORTED_CLASS: I2.Loc.LocalizeTarget_UnityStandard_VideoPlayer

using UnityEngine;
using UnityEngine.Video;

namespace I2.Loc
{
    public class LocalizeTarget_UnityStandard_VideoPlayer : LocalizeTarget<VideoPlayer>
    {
        // PORTED_RVA: 0x8c90148
        static LocalizeTarget_UnityStandard_VideoPlayer()
        {
            AutoRegister();
        }

        // PORTED_RVA: 0x8c9014c
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<VideoPlayer, LocalizeTarget_UnityStandard_VideoPlayer>
            {
                Name = "VideoPlayer",
                Priority = 100
            });
        }

        // PORTED_RVA: 0x8c90210
        public override eTermType GetPrimaryTermType(Localize cmp)
        {
            return eTermType.Video;
        }

        // PORTED_RVA: 0x8c90218
        public override eTermType GetSecondaryTermType(Localize cmp)
        {
            return eTermType.Text;
        }

        // PORTED_RVA: 0x8c90220
        public override bool CanUseSecondaryTerm()
        {
            return false;
        }

        // PORTED_RVA: 0x8c90228
        public override bool AllowMainTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c90230
        public override bool AllowSecondTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c90238
        public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
        {
            VideoClip clip = mTarget.clip;
            primaryTerm = (clip != null) ? clip.name : string.Empty;
            secondaryTerm = null;
        }

        // PORTED_RVA: 0x8c9030c
        public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
        {
            VideoClip oldClip = mTarget.clip;
            if (oldClip == null || oldClip.name != mainTranslation)
            {
                mTarget.clip = cmp.FindTranslatedObject<VideoClip>(mainTranslation);
            }
        }

        // PORTED_RVA: 0x8c90408
        public LocalizeTarget_UnityStandard_VideoPlayer()
        {
        }
    }
}
