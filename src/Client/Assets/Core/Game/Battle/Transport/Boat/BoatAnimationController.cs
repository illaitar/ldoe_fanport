// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Boat.BoatAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Boat
{
    public sealed class BoatAnimationController : global::Assets.Core.Game.Battle.Transport.TransportAnimationController
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Animator _animator;

        // PORTED_RVA: 0x4a656a4
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4a656a8
        public void AnimateDrive(int driveTriggerId)
        {
            _animator.SetTrigger(driveTriggerId);
        }

        // PORTED_RVA: 0x4a656c0
        protected override void OnDispose()
        {
            base.OnDispose();
            _animator.StopPlayback();
        }

        // PORTED_RVA: 0x4a656ec
        public BoatAnimationController()
        {
        }
    }
}
