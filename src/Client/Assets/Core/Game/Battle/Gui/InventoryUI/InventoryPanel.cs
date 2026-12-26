// PORTED_CLASS: Assets.Core.Game.Battle.Gui.InventoryUI.InventoryPanel
namespace Assets.Core.Game.Battle.Gui.InventoryUI
{
    public class InventoryPanel
    {
        private readonly global::UnityEngine.Transform _parent;
        private readonly global::Assets.Core.Models.Dialogs.InventoryPanelDescription _description;
        private global::UnityEngine.GameObject _container;
        private bool _destroyed;

        // PORTED_RVA: 0x4ca2a28
        public InventoryPanel(global::Assets.Core.Models.Dialogs.InventoryPanelDescription description, global::UnityEngine.Transform parent)
        {
            _description = description;
            _parent = parent;
        }

        // PORTED_RVA: 0x4ca2a6c
        public void SetContainer(global::UnityEngine.GameObject container)
        {
            _container = container;
        }

        // PORTED_RVA: 0x4ca2a74
        public void DestroyPanel()
        {
            if (_description.Unload && _container != null)
            {
                global::UnityEngine.Object.Destroy(_container.gameObject);
                _destroyed = true;
            }
        }

        // PORTED_RVA: 0x4ca2b2c
        public global::UnityEngine.GameObject GetContainer()
        {
            if (_container == null || _destroyed)
            {
                _container = Load();
                _destroyed = false;
            }
            return _container;
        }

        // PORTED_RVA: 0x4ca2bc0
        private global::UnityEngine.GameObject Load()
        {
            global::UnityEngine.GameObject prefab = global::Assets.Core.Manager.GameManager.Instance.LoadManager
                .GetLoader(global::Assets.Core.Manager.LoaderType.InventoryPanel)
                .Get<global::UnityEngine.GameObject>(_description.PathBundle);
            return global::UnityEngine.Object.Instantiate(prefab, _parent);
        }
    }
}
