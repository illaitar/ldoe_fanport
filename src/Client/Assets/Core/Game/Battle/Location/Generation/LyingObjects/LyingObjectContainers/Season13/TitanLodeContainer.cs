// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season13.TitanLodeContainer
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season13
{
    public class TitanLodeContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.DestoyableDoorContainer
    {
        private bool _dead;
        [global::UnityEngine.SpaceAttribute]
        private readonly int _lootedAnimationKey;

        // PORTED_RVA: 0x4afddc0
        public override void InitTrigger(bool state)
        {
            base.InitTrigger(state);
            SetObjectState(state);
        }

        // PORTED_RVA: 0x4afdec4
        public override void UpdateTrigger(bool state)
        {
            base.UpdateTrigger(state);
            SetObjectState(state);
        }

        // PORTED_RVA: 0x4afdef0
        public override void InitLocationIntDataItem(int value)
        {
            _dead = value < 1;
        }

        // PORTED_RVA: 0x4afdf00
        public override void UpdateLocationIntDataItem(int oldValue, int newValue, float delay)
        {
            _dead = newValue < 1;
        }

        // PORTED_RVA: 0x4afddec
        private void SetObjectState(bool state)
        {
            if (_dead && !state)
            {
                if (Animator != null)
                {
                    Animator.SetTrigger(_lootedAnimationKey);
                }
                if (MiniMapIcon)
                {
                    MiniMapIcon.SetSafeActive(false);
                }
            }
        }

        // PORTED_RVA: 0x4afdf10
        public TitanLodeContainer()
        {
            _lootedAnimationKey = global::UnityEngine.Animator.StringToHash("looted");
        }
    }
}
