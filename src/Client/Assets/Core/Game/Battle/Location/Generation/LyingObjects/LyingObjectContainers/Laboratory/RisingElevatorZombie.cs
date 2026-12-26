// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory.RisingElevatorZombie
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory
{
    public class RisingElevatorZombie : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SimpleDoorContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ITransformPlatformLocationObjectContainer
    {
        public global::UnityEngine.Transform PlatformTransform;
        private readonly int CloseAnimationKey;
        private readonly int ClosedAnimationKey;

        // PORTED_RVA: 0x4b0100c
        public global::UnityEngine.Transform GetTransportPlatformTransform()
        {
            return PlatformTransform;
        }

        // PORTED_RVA: 0x4b01014
        protected override void CloseAnimation(bool immediately)
        {
            StopSound();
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

        // PORTED_RVA: 0x4b01114
        public RisingElevatorZombie()
        {
            CloseAnimationKey = global::UnityEngine.Animator.StringToHash("close");
            ClosedAnimationKey = global::UnityEngine.Animator.StringToHash("closed");
        }
    }
}
