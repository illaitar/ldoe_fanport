// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravoWaterContainer
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class BunkerBravoWaterContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform MoveTransform;
        public float Distance;
        public global::UnityEngine.GameObject Water;
        private global::UnityEngine.Vector3 _position;

        // PORTED_RVA: 0x4aec600
        public void InitTrigger(bool state)
        {
            _position = MoveTransform.position;
            Switch(state);
        }

        // PORTED_RVA: 0x4aec70c
        public void UpdateTrigger(bool state)
        {
            Switch(state);
        }

        // PORTED_RVA: 0x4aec640
        private void Switch(bool state)
        {
            _ = MoveTransform.position;
            MoveTransform.position = new global::UnityEngine.Vector3(_position.x, state ? -Distance : _position.y, _position.z);
            if (Water != null)
            {
                Water.SetSafeActive(!state);
            }
        }

        // PORTED_RVA: 0x4aec710
        public BunkerBravoWaterContainer()
        {
        }
    }
}
