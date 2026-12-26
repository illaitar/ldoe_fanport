// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingRecipeSpiceController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Inventory.Cooking.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingRecipeSpiceController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        [SerializeField]
        private CookingRecipeSpiceContainer _container;
        private GameManager _manager;
        private readonly List<IInventories> _cachedInventories = new List<IInventories>();
        private InventoryStackView _stackView;
        private Selection<InventoryStackView> _spiceSelection;
        private bool _isPremium;
        private int _currentAmount;
        private KitchenWorkbench _kitchenWorkbench;
        private KitchenWorkbenchViewDescription _dialogView;

        // PORTED_RVA: 0x50fdc90
        public void Init(GameManager manager, KitchenWorkbench kitchenWorkbench, string stackId, Selection<InventoryStackView> spiceSelection, bool isPremium)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _kitchenWorkbench = kitchenWorkbench;
            _spiceSelection = spiceSelection;
            _isPremium = isPremium;
            _stackView = _manager.References.InventoryStackViews[stackId];
            SetAndAttachInventories();
            _dialogView = new KitchenWorkbenchViewDescription(_manager.References.ContentViews["kitchen_workbench_dialog"].ParamsNode);
            _container.Icon.sprite = _manager.LoadManager.GetSprite(_stackView.Sprite);
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x51029b8
        private void SetAndAttachInventories()
        {
            foreach (CommonInventoriesContext context in _manager.References.InventoriesGetters[_kitchenWorkbench.Description.InventoriesGetterId].InventoriesGetter.GetInventories(_manager.Player))
            {
                context.Inventories.InventoryChanged += OnInventoryChanged;
                _cachedInventories.Add(context.Inventories);
            }
        }

        // PORTED_RVA: 0x5103148
        private void ClearAndDetachCachedInventories()
        {
            foreach (IInventories inventories in _cachedInventories)
            {
                inventories.InventoryChanged -= OnInventoryChanged;
            }
            _cachedInventories.Clear();
        }

        // PORTED_RVA: 0x5103038
        private void Attach()
        {
            _container.ButtonBuy.onClick.AddListener(OnBuyButtonClicked);
            _spiceSelection.Selected += OnSpiceSelected;
        }

        // PORTED_RVA: 0x5103378
        private void Detach()
        {
            _container.ButtonBuy.onClick.RemoveListener(OnBuyButtonClicked);
            _spiceSelection.Selected -= OnSpiceSelected;
        }

        // PORTED_RVA: 0x5103488
        private void OnBuyButtonClicked()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                "shop",
                new Dictionary<string, object>
                {
                    { "category", _dialogView.SpiceShopCategory }
                });
        }

        // PORTED_RVA: 0x51035b0
        private void OnSpiceSelected(Selection<InventoryStackView> self, InventoryStackView oldItem, InventoryStackView newItem)
        {
            UpdateSelection(newItem);
        }

        // PORTED_RVA: 0x51035b8
        private void UpdateSelection(InventoryStackView newItem)
        {
            _container.SelectionGo.SetSafeActive(_stackView == newItem);
        }

        // PORTED_RVA: 0x51035e0
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5102f0c
        private void UpdateView()
        {
            _currentAmount = _cachedInventories.Sum(inventory => inventory.GetStackAmount(_stackView.Id));
            _container.AmountState.State = _currentAmount < 1 ? 1 : 0;
            _container.CurrentAmount.text = _currentAmount.ToString();
            _container.ButtonBuy.gameObject.SetSafeActive(_currentAmount < 1 && _isPremium);
        }

        // PORTED_RVA: 0x51035e4
        public void OnPointerClick(PointerEventData eventData)
        {
            if (_currentAmount < 1)
            {
                return;
            }
            _spiceSelection.Item = _spiceSelection.Item == _stackView ? null : _stackView;
        }

        // PORTED_RVA: 0x5103668
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            Detach();
            ClearAndDetachCachedInventories();
        }

        // PORTED_RVA: 0x5103698
        public CookingRecipeSpiceController()
        {
        }
    }
}
