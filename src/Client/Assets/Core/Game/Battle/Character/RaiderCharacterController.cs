// PORTED_CLASS: Assets.Core.Game.Battle.Character.RaiderCharacterController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;

namespace Assets.Core.Game.Battle.Character
{
    public class RaiderCharacterController : TraderCharacterController
    {
        private FollowPointer _followPointer;
        private FollowTransformTarget _followTarget;

        // PORTED_RVA: 0x4bc91b0
        protected override void OnInit()
        {
            _followPointer = _battleController.BattleUiController.Container.HealerFollowPointer;
            if (_followPointer.IsCurrentlyUsed)
            {
                _followPointer.StopFollow();
            }
            _followTarget = new FollowTransformTarget(transform, false);
            _followPointer.Follow(_followTarget);
            base.OnInit();
        }

        // PORTED_RVA: 0x4bc9500
        public override void Dispose()
        {
            _followPointer.StopFollow();
            _followTarget.Dispose();
            base.Dispose();
        }

        // PORTED_RVA: 0x4bc9744
        protected override void CallOnDead()
        {
            _followPointer.StopFollow();
            base.CallOnDead();
        }

        // PORTED_RVA: 0x4bc9770
        protected override void OnCharacterLeaveLocation()
        {
            base.OnCharacterLeaveLocation();
            _followPointer.StopFollow();
        }

        // PORTED_RVA: 0x4bc9798
        public RaiderCharacterController()
        {
        }
    }
}
