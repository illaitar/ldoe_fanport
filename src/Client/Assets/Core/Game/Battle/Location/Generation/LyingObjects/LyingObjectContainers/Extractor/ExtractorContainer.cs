// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Extractor.ExtractorContainer
using Assets.Core.Any.HpHud;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Extractor
{
    public sealed class ExtractorContainer : LyingObjectContainer, ILocationIntDataItemObjectContainer, ILyingObjectTriggerContainer, ILocationSbyteDataItemObjectContainer, IHpBarObjectContainer
    {
        [Space]
        public UsePointLyingObjectController RewardUsePoint;
        [SerializeField]
        private Transform _hpBarTransform;
        [SerializeField]
        private Transform _followTargetTransform;
        private MainUiHudLocationObjectController _hpHudController;

        // PORTED_RVA: 0x4b03530
        [field: SerializeField]
        public StateElementBase ExtractorState { get; private set; }

        // PORTED_RVA: 0x4b03540
        [field: SerializeField]
        public StateUnityEvent ExtractorProgressState { get; private set; }

        // PORTED_RVA: 0x4b03550
        [field: SerializeField]
        public StateElementBase ExtractorDragBoxState { get; private set; }

        // PORTED_RVA: 0x4b03560
        [field: SerializeField]
        public bool UseBrokenVisualOnPendingStart { get; private set; }

        // PORTED_RVA: 0x4b03570
        public Transform GetFollowTargetTransform()
        {
            return _followTargetTransform;
        }

        // PORTED_RVA: 0x4b03578
        public override Transform GetHpBarTransform()
        {
            if (_hpBarTransform == null)
            {
                return transform;
            }
            return _hpBarTransform;
        }

        // PORTED_RVA: 0x4b035f8
        public void SetHpHudController(MainUiHudLocationObjectController controller)
        {
            _hpHudController = controller;
        }

        // PORTED_RVA: 0x4b03600
        public void SetHpBarVisible(bool visible)
        {
            if (_hpHudController == null)
            {
                return;
            }
            GameObject cachedGo = _hpHudController.CachedGo;
            if (cachedGo.activeSelf != visible)
            {
                cachedGo.SetActive(visible);
            }
        }

        // PORTED_RVA: 0x4b0362c
        public void UpdateProgressState(float value)
        {
            if (ExtractorProgressState != null)
            {
                ExtractorProgressState.State = (int)(ExtractorProgressState.States.Count * value);
            }
        }

        // PORTED_RVA: 0x4b03708
        public void UpdateDragBoxByDifficulty(int value)
        {
            if (ExtractorDragBoxState != null)
            {
                ExtractorDragBoxState.State = value;
            }
        }

        // PORTED_RVA: 0x4b037a4
        public void InitLocationIntDataItem(int value)
        {
        }

        // PORTED_RVA: 0x4b037a8
        public void UpdateLocationIntDataItem(int oldValue, int newValue, float delay)
        {
        }

        // PORTED_RVA: 0x4b037ac
        public void InitTrigger(bool state)
        {
        }

        // PORTED_RVA: 0x4b037b0
        public void UpdateTrigger(bool state)
        {
        }

        // PORTED_RVA: 0x4b037b4
        public void InitLocationSbyteDataItem(sbyte value)
        {
        }

        // PORTED_RVA: 0x4b037b8
        public void UpdateLocationSbyteDataItem(sbyte oldValue, sbyte newValue)
        {
        }

        // PORTED_RVA: 0x4b037bc
        public ExtractorContainer()
        {
        }
    }
}
