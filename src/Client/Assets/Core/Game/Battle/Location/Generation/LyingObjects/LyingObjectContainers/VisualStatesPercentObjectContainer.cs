// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.VisualStatesPercentObjectContainer
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class VisualStatesPercentObjectContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILimitedResourceComponentController
    {
        [global::System.Serializable]
        public struct VisualState
        {
            [global::UnityEngine.RangeAttribute(0f, 1f)]
            public float Percent;
            public global::UnityEngine.GameObject StateRootGo;
        }

        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.VisualStatesPercentObjectContainer.VisualState> States;
        private int _currentStateId;

        // PORTED_RVA: 0x4af206c
        public void InitResource(string resourceId, double maximum, double value)
        {
            _currentStateId = GetStateId((float)(value / maximum));
            UpdateVisual(_currentStateId);
        }

        // PORTED_RVA: 0x4af2248
        public void UpdateResource(string resourceId, double maximum, double oldValue, double newValue)
        {
            int stateId = GetStateId((float)(newValue / maximum));
            if (stateId != _currentStateId)
            {
                _currentStateId = stateId;
                UpdateVisual(_currentStateId);
            }
        }

        // PORTED_RVA: 0x4af2094
        private int GetStateId(float percent)
        {
            int result = 0;
            for (int i = 0; i < States.Count; i++)
            {
                if (percent < States[i].Percent)
                {
                    return result;
                }
                result = i;
            }
            return result;
        }

        // PORTED_RVA: 0x4af2164
        public void UpdateVisual(int stateId)
        {
            for (int i = 0; i < States.Count; i++)
            {
                if (States[i].StateRootGo != null)
                {
                    States[i].StateRootGo.SetSafeActive(stateId == i);
                }
            }
        }

        // PORTED_RVA: 0x4af2284
        public VisualStatesPercentObjectContainer()
        {
        }
    }
}
