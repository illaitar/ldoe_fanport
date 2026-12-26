// PORTED_CLASS: Assets.Core.Game.Battle.Builder.PlayerInventoryStorageDecorationStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class PlayerInventoryStorageDecorationStructureController : global::Assets.Core.Game.Battle.Builder.DecorationStructureController
    {
        public global::UnityEngine.Renderer[] ViewStatesRenderers;
        private global::Assets.Core.Models.InventoryModels.IInventories _inventories;
        private global::UnityEngine.Renderer _currentRenderer;

        // PORTED_RVA: 0x4c41800
        protected override void OnInit()
        {
            base.OnInit();
            var description = (global::Assets.Core.Models.Builder.Building.PlayerInventoryStorageBuildingDescription)Manager.References.BuilderFurnitures[StructureView.Id];
            _inventories = Manager.Player.PlayerInventories.Get(description.InventoryId);
            _inventories.InventoryChanged += OnInventoryChange;
            UpdateViewState();
        }

        // PORTED_RVA: 0x4c41c54
        private void OnInventoryChange(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            UpdateViewState();
        }

        // PORTED_RVA: 0x4c419d8
        private void UpdateViewState()
        {
            if (ViewStatesRenderers.Length == 0 || _inventories.CellsCount() == 0 || _inventories.OccupiedCellsCount() == 0)
            {
                SetViewState(0);
                return;
            }

            int statesCount = ViewStatesRenderers.Length - 1;
            int step = statesCount != 0 ? _inventories.CellsCount() / statesCount : 0;
            int stateId = global::UnityEngine.Mathf.CeilToInt((float)_inventories.OccupiedCellsCount() / step);
            SetViewState(stateId);
        }

        // PORTED_RVA: 0x4c41c58
        private void SetViewState(int stateId)
        {
            if (ViewStatesRenderers.Length == 0)
            {
                return;
            }

            int clampedState = global::UnityEngine.Mathf.Clamp(stateId, 0, ViewStatesRenderers.Length - 1);
            foreach (var renderer in ViewStatesRenderers)
            {
                renderer.gameObject.SetActive(false);
            }

            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(ViewStatesRenderers[clampedState].gameObject, true);
            if (_currentRenderer != null)
            {
                Container.Renderers.Remove(_currentRenderer);
            }

            _currentRenderer = ViewStatesRenderers[clampedState];
            Container.Renderers.Add(_currentRenderer);
        }

        // PORTED_RVA: 0x4c41e60
        public override void Dispose()
        {
            base.Dispose();
            _inventories.InventoryChanged -= OnInventoryChange;
        }

        // PORTED_RVA: 0x4c41f60
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return Building.CheckToSelect(BattleController.BattleContext, Manager.Player.Character);
        }

        // PORTED_RVA: 0x4c42030
        public PlayerInventoryStorageDecorationStructureController()
        {
        }
    }
}
