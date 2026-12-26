// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingRecipeItemController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingRecipeItemController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private RectTransform _root;
        [SerializeField]
        private Image _icon;
        [SerializeField]
        private CustomText _needAmount;
        [SerializeField]
        private CustomText _currentAmount;
        private GameManager _manager;
        private InventoryStackView _stackView;
        private readonly List<IInventories> _cachedInventories = new List<IInventories>();
        private KitchenWorkbench _kitchenWorkbench;

        // PORTED_RVA: 0x50fdc38
        public void Init(GameManager manager, KitchenWorkbench kitchenWorkbench)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _kitchenWorkbench = kitchenWorkbench;
            SetAndAttachInventories();
        }

        // PORTED_RVA: 0x50fe13c
        public void UpdatePrice(string stackId, int amount)
        {
            _stackView = _manager.References.InventoryStackViews[stackId];
            UpdateIcon();
            UpdateNeedAmount(amount);
            UpdateCurrentStackAmount();
        }

        // PORTED_RVA: 0x5101d5c
        private void SetAndAttachInventories()
        {
            IInventoriesGetter getter = _manager.References.InventoriesGetters[_kitchenWorkbench.Description.InventoriesGetterId].InventoriesGetter;
            foreach (CommonInventoriesContext context in getter.GetInventories(_manager.Player))
            {
                context.Inventories.InventoryChanged += OnInventoryChanged;
                _cachedInventories.Add(context.Inventories);
            }
        }

        // PORTED_RVA: 0x510245c
        private void ClearAndDetachCachedInventories()
        {
            foreach (IInventories inventories in _cachedInventories)
            {
                inventories.InventoryChanged -= OnInventoryChanged;
            }

            _cachedInventories.Clear();
        }

        // PORTED_RVA: 0x510268c
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateCurrentStackAmount();
        }

        // PORTED_RVA: 0x51022b0
        private void UpdateIcon()
        {
            _icon.sprite = _manager.LoadManager.GetSprite(_stackView.Sprite);
        }

        // PORTED_RVA: 0x51022fc
        private void UpdateNeedAmount(int amount)
        {
            _needAmount.text = "/" + amount.ToString();
        }

        // PORTED_RVA: 0x5102384
        private void UpdateCurrentStackAmount()
        {
            if (_stackView == null)
            {
                return;
            }

            int count = _cachedInventories.Sum(inventory => inventory.GetStackAmount(_stackView.Id));
            _currentAmount.text = count.ToString();
        }

        // PORTED_RVA: 0x5102690
        public void OnPointerDown(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.ShowTooltip(
                _stackView.Name,
                _stackView.Description,
                _root.position,
                Vector3.up * _root.rect.height * 0.5f);
        }

        // PORTED_RVA: 0x51027c8
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x51027f4
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _manager.ModelView.TooltipModelView.HideTooltip();
            ClearAndDetachCachedInventories();
        }

        // PORTED_RVA: 0x5102844
        public CookingRecipeItemController()
        {
        }
    }
}
