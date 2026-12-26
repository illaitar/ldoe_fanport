// PORTED_CLASS: Assets.Core.Game.Battle.Target.TutorialExitLabelTargetController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class TutorialExitLabelTargetController : global::Assets.Core.Game.Battle.Target.TargetController
    {
        public double Delta;

        // PORTED_RVA: 0x4a75a20
        public void SetText(string text)
        {
            ((global::Assets.Core.Game.Battle.Target.TutorialExitLabelContainer)Container).Text.text =
                global::I2.Loc.LocalizationManager.GetTermTranslation(text);
        }

        // PORTED_RVA: 0x4a75b14
        public void Rotate(int angle)
        {
            ((global::Assets.Core.Game.Battle.Target.TutorialExitLabelContainer)Container).RootTransform.localRotation =
                global::UnityEngine.Quaternion.Euler(0f, 0f, angle);
        }

        // PORTED_RVA: 0x4a75bd4
        public void PlayAnimation()
        {
            ((global::Assets.Core.Game.Battle.Target.TutorialExitLabelContainer)Container).TextAnimation.Play();
        }

        // PORTED_RVA: 0x4a75c5c
        public TutorialExitLabelTargetController()
        {
        }
    }
}
