// PORTED_CLASS: Assets.Core.Game.Battle.Target.TutorialExitController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class TutorialExitController : global::Assets.Core.Game.Battle.Target.TargetController
    {
        // PORTED_RVA: 0x4a758bc
        public void SetAngleRotator(global::Assets.Core.Game.Battle.Target.IAngleRotator rotator)
        {
            ((global::Assets.Core.Game.Battle.Target.TutorialExitContainer)Container).SetAngleRotator(rotator);
        }

        // PORTED_RVA: 0x4a75944
        public void UpdateArrow()
        {
            ((global::Assets.Core.Game.Battle.Target.TutorialExitContainer)Container).ChangeAngle();
        }

        // PORTED_RVA: 0x4a759c0
        public TutorialExitController()
        {
        }
    }
}
