// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.VisualStatesObjectContainer
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class VisualStatesObjectContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IResourceComponentController
    {
        [global::System.Serializable]
        public struct VisualState
        {
            public int Amount;
            public global::UnityEngine.GameObject StateRootGo;
        }

        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.VisualStatesObjectContainer.VisualState> States;
        private int _currentStateId;

        // PORTED_RVA: 0x4af1e74
        public void InitResource(string resourceId, double value)
        {
            _currentStateId = GetStateId((int)value);
            UpdateVisual(_currentStateId);
        }

        // PORTED_RVA: 0x4af2018
        public void UpdateResource(string resourceId, double oldValue, double newValue)
        {
            int stateId = GetStateId((int)newValue);
            if (stateId != _currentStateId)
            {
                _currentStateId = stateId;
                UpdateVisual(_currentStateId);
            }
        }

        // PORTED_RVA: 0x4af1eac
        private int GetStateId(int amount)
        {
            int result = 0;
            for (int i = 0; i < States.Count; i++)
            {
                if (amount < States[i].Amount)
                {
                    return result;
                }
                result = i;
            }
            return result;
        }

        // PORTED_RVA: 0x4af1f78
        public void UpdateVisual(int stateId)
        {
            for (int i = 0; i < States.Count; i++)
            {
                States[i].StateRootGo.SetSafeActive(stateId == i);
            }
        }

        // PORTED_RVA: 0x4af2064
        public VisualStatesObjectContainer()
        {
        }
    }
}
