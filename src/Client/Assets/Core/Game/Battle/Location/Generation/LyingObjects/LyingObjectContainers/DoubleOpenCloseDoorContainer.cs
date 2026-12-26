// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.DoubleOpenCloseDoorContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class DoubleOpenCloseDoorContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.OpenCloseDoorContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.Tween.TweenVector3Animation SecondTweenAnimation;

        // PORTED_RVA: 0x4aee708
        protected override void OpenAnimation(bool immediately)
        {
            if (Animator != null)
            {
                Animator.SetTrigger(immediately ? OpenedKey : OpenKey);
                return;
            }
            if (TweenAnimation != null)
            {
                TweenAnimation.Play(immediately);
                SecondTweenAnimation.Play(immediately);
            }
        }

        // PORTED_RVA: 0x4aee88c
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
                SecondTweenAnimation.PlayInvert(immediately);
            }
        }

        // PORTED_RVA: 0x4aee998
        public DoubleOpenCloseDoorContainer()
        {
        }
    }
}
