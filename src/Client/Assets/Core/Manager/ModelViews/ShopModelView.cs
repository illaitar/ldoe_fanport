// PORTED_CLASS: Assets.Core.Manager.ModelViews.ShopModelView
using System;
using Assets.Core.Game.Scenes;
using Assets.Core.Game.Shop.Controllers;

namespace Assets.Core.Manager.ModelViews
{
    public class ShopModelView
    {
        // PORTED_RVA: 0x58491f8
        // PORTED_RVA: 0x5849294
        public event Action OnShopRebuildRequest;

        // PORTED_RVA: 0x5849330
        // PORTED_RVA: 0x58493cc
        public event Action OnShopSceneInited;

        // PORTED_RVA: 0x5849468
        // PORTED_RVA: 0x5849504
        public event Action OnShopChanged;

        // PORTED_RVA: 0x58495a0
        // PORTED_RVA: 0x5849650
        public event Action<string> CategoryChanged;

        // PORTED_RVA: 0x58491f0
        public IResourcesContext ResourcesContext { get; } = new ResourcesContext();

        // PORTED_RVA: 0x5849700
        // PORTED_RVA: 0x5849708
        public string CurrentSectionId { get; private set; }

        // PORTED_RVA: 0x5849710
        // PORTED_RVA: 0x5849718
        public bool IsShopInited { get; private set; }

        // PORTED_RVA: 0x5849720
        public void SetShopInited()
        {
            IsShopInited = true;
            OnShopChanged?.Invoke();
        }

        // PORTED_RVA: 0x5849744
        public void CallShopChanged()
        {
            OnShopChanged?.Invoke();
        }

        // PORTED_RVA: 0x5849760
        public void ResetShop()
        {
            IsShopInited = false;
        }

        // PORTED_RVA: 0x5849768
        public void RebuildShop()
        {
            OnShopRebuildRequest?.Invoke();
        }

        // PORTED_RVA: 0x5849784
        public void ShopSceneInited()
        {
            OnShopSceneInited?.Invoke();
        }

        // PORTED_RVA: 0x58497a0
        public void RegisterCategoryChanged(ShopCategoryControllerBase oldItem, ShopCategoryControllerBase newItem)
        {
            CurrentSectionId = newItem != null ? newItem.Description.Id : null;
            CategoryChanged?.Invoke(CurrentSectionId);
        }

        // PORTED_RVA: 0x583f8a4
        public ShopModelView()
        {
        }
    }
}
