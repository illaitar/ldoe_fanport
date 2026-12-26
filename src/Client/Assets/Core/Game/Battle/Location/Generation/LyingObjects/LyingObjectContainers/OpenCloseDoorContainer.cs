// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.OpenCloseDoorContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class OpenCloseDoorContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SimpleDoorContainer
    {
        protected readonly int CloseAnimationKey;
        protected readonly int ClosedAnimationKey;

        // PORTED_RVA: 0x4aef6e8
        protected override void CloseAnimation(bool immediately)
        {
            if (Animator != null)
            {
                Animator.SetTrigger(immediately ? ClosedAnimationKey : CloseAnimationKey);
                return;
            }
            if (TweenAnimation != null)
            {
                TweenAnimation.PlayInvert(immediately);
            }
        }

        // PORTED_RVA: 0x4aee99c
        public OpenCloseDoorContainer()
        {
            CloseAnimationKey = global::UnityEngine.Animator.StringToHash("close");
            ClosedAnimationKey = global::UnityEngine.Animator.StringToHash("closed");
        }
    }
}
