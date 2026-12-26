// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.GasStation.GasStationPalletContainer
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.GasStation
{
    public class GasStationPalletContainer : LyingObjectContainer, ILocationResourceToKeyObjectContainer
    {
        [Space]
        public Transform BoxPlacer;
        private DragBoxEquipmentController _dragBoxController;

        // PORTED_RVA: 0x4b0206c
        public void InitLocationResourceToKey(string key)
        {
            UpdateView(key);
        }

        // PORTED_RVA: 0x4b022d0
        public void UpdateLocationResourceToKey(string oldKey, string newKey)
        {
            UpdateView(newKey);
        }

        // PORTED_RVA: 0x4b02070
        private void UpdateView(string key)
        {
            if (_dragBoxController == null && !string.IsNullOrEmpty(key))
            {
                _dragBoxController = ViewContext.CacheManager.Take<DragBoxEquipmentController>(CacheType.Object, key);
                _dragBoxController.Init(ViewContext.CacheManager);
                _dragBoxController.CachedTransform.SetParent(BoxPlacer, false);
            }
        }

        // PORTED_RVA: 0x4b022d8
        public override void Dispose()
        {
            if (_dragBoxController != null)
            {
                _dragBoxController.Dispose();
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4aff084
        public GasStationPalletContainer()
        {
        }
    }
}
