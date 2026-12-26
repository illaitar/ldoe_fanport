// PORTED_CLASS: I2.Loc.LocalizeTarget_UnityStandard_AudioSource

using UnityEngine;

namespace I2.Loc
{
    public class LocalizeTarget_UnityStandard_AudioSource : LocalizeTarget<AudioSource>
    {
        // PORTED_RVA: 0x8c8e7bc
        static LocalizeTarget_UnityStandard_AudioSource()
        {
            AutoRegister();
        }

        // PORTED_RVA: 0x8c8e7c0
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<AudioSource, LocalizeTarget_UnityStandard_AudioSource>
            {
                Name = "AudioSource",
                Priority = 100
            });
        }

        // PORTED_RVA: 0x8c8e884
        public override eTermType GetPrimaryTermType(Localize cmp)
        {
            return eTermType.AudioClip;
        }

        // PORTED_RVA: 0x8c8e88c
        public override eTermType GetSecondaryTermType(Localize cmp)
        {
            return eTermType.Text;
        }

        // PORTED_RVA: 0x8c8e894
        public override bool CanUseSecondaryTerm()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8e89c
        public override bool AllowMainTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8e8a4
        public override bool AllowSecondTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8e8ac
        public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
        {
            AudioClip clip = mTarget.clip;
            primaryTerm = clip ? clip.name : string.Empty;
            secondaryTerm = null;
        }

        // PORTED_RVA: 0x8c8e97c
        public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
        {
            bool bIsPlaying = (mTarget.isPlaying || mTarget.loop) && Application.isPlaying;
            AudioClip oldClip = mTarget.clip;
            AudioClip newClip = cmp.FindTranslatedObject<AudioClip>(mainTranslation);
            if (oldClip != newClip)
            {
                mTarget.clip = newClip;
            }
            if (bIsPlaying && (bool)mTarget.clip)
            {
                mTarget.Play();
            }
        }

        // PORTED_RVA: 0x8c8eb10
        public LocalizeTarget_UnityStandard_AudioSource()
        {
        }
    }
}
