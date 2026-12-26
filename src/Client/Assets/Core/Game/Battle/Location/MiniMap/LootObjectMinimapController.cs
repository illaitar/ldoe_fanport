// PORTED_CLASS: Assets.Core.Game.Battle.Location.MiniMap.LootObjectMinimapController
using Assets.Core.Any;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.LootObjects.Views;
using Client.Models.References;

namespace Assets.Core.Game.Battle.Location.MiniMap
{
    public sealed class LootObjectMinimapController : BaseCoreController
    {
        private readonly References _references;
        private readonly LootObjectModel _model;
        private readonly LootObjectView _lootObjectView;
        private readonly MinimapIconController _minimapIcon;

        // PORTED_RVA: 0x4ac69f0
        public LootObjectMinimapController(References references, LootObjectModel model, MinimapIconController minimapIcon)
        {
            _references = references;
            _model = model;
            _lootObjectView = references.LootObjectViews[model.LootDescription.Id];
            _minimapIcon = minimapIcon;
        }

        // PORTED_RVA: 0x4ac6ab4
        protected override void OnActivate()
        {
            UpdateIcon();
            Attach();
        }

        // PORTED_RVA: 0x4ac6acc
        private void UpdateIcon()
        {
            if (_lootObjectView.MinimapMeshes.Count != 0 && !(_minimapIcon == null))
            {
                _lootObjectView.MinimapMeshes.TryGetValue(GetCurrentStateId(), out string value);
                _minimapIcon.MeshFilter.sharedMesh = _references.MinimapMeshesSO.GetMesh(value);
            }
        }

        // PORTED_RVA: 0x4ac6d40
        private string GetCurrentStateId()
        {
            if (_model.UnlockModel.IsUnlocked)
            {
                if (!_model.Inventories.IsEmpty())
                {
                    return "opened";
                }
                return "empty";
            }
            string key = string.Format("active_lock_count_{0}", _model.UnlockModel.LockedCount);
            if (!_lootObjectView.MinimapMeshes.ContainsKey(key))
            {
                return "default";
            }
            return key;
        }

        // PORTED_RVA: 0x4ac6ef0
        private void OnUnlockModelChanged(bool state)
        {
            UpdateIcon();
        }

        // PORTED_RVA: 0x4ac6ef4
        private void OnInventoriesChanged(IInventories inventories)
        {
            UpdateIcon();
        }

        // PORTED_RVA: 0x4ac6be8
        private void Attach()
        {
            _model.Inventories.InventoryChanged += OnInventoriesChanged;
            _model.UnlockModel.OnChanged += OnUnlockModelChanged;
        }

        // PORTED_RVA: 0x4ac6ef8
        private void Detach()
        {
            _model.Inventories.InventoryChanged -= OnInventoriesChanged;
            _model.UnlockModel.OnChanged -= OnUnlockModelChanged;
        }

        // PORTED_RVA: 0x4ac7050
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
