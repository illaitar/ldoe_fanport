// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.NewBuildPanelItemController
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public sealed class NewBuildPanelItemController : BaseBuilderItemController, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private NewBuildPanelItemContainer _container;
        private IBuildingDescription _buildingDescription;
        private BuilderController _builderController;
        private IInventoryStacksPrice _inventoryStacksPrice;
        private IInventories[] _inventories;
        private Selection<BaseBuilderItemController> _selectedBuilderItem;
        private IRequirementObserver _builderRequirementObserver;
        private CommunicationsUiDrawer _communicationsUiDrawer;
        private bool _priceTooltipShowed;
        private bool _needUpdate;
        private Vector3 _lastRectSize;
        private BuilderItemDataProvider _dataProvider;

        // PORTED_RVA: 0x4cba910
        // PORTED_RVA: 0x4cba918
        public StructureView StructureView { get; private set; }

        // PORTED_RVA: 0x4cba920
        protected override void OnInit(GameManager manager, BuilderItemDataProvider dataProvider)
        {
            _dataProvider = dataProvider;
            _builderController = dataProvider.BuilderController;
            _buildingDescription = dataProvider.BuildingDescription;
            StructureView = GetStructureView();
            _inventoryStacksPrice = BuilderItemUtils.GetBuildingInventoryStacksPrice(_buildingDescription);
            _inventories = _inventoryStacksPrice.GetInventories(manager.Player).Select(inventoryContext => inventoryContext.Inventories).ToArray();
            _selectedBuilderItem = dataProvider.SelectedBuilderItem;
            _builderRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(StructureView.BuilderRequirement.Type, manager.Player, StructureView.BuilderRequirement);
            _communicationsUiDrawer = new CommunicationsUiDrawer(_buildingDescription, Manager, _container);
            Manager.Player.AddStateTrigger("builder_item_" + dataProvider.SubsectionDataProvider.Description.Id);
            InitView();
        }

        // PORTED_RVA: 0x4cbae5c
        private StructureView GetStructureView()
        {
            if (Manager.References.GradesViews.TryGetValue(_buildingDescription.Id, out StructureView view))
            {
                return view;
            }
            Manager.References.FurnitureViews.TryGetValue(_buildingDescription.Id, out view);
            return view;
        }

        // PORTED_RVA: 0x4cbafe8
        private void InitView()
        {
            _container.RootGo.SetSafeActive(true);
            Manager.References.InventoryStackViews.TryGetValue(_buildingDescription.Id, out InventoryStackView stackView);
            string labelTerm = stackView?.Name ?? StructureView.Name;
            string spriteName = stackView?.Sprite ?? StructureView.Sprite;
            _container.SetStaticView(LocalizationManager.GetTermTranslation(labelTerm, true), Manager.LoadManager.GetSprite(spriteName));
            _communicationsUiDrawer.DrawCommunications();
            _container.FillStackPrices(Manager, _inventoryStacksPrice, _inventories);
            _container.ChangeUIId("builder_item_" + _buildingDescription.Id);
            UpdateView();
        }

        // PORTED_RVA: 0x4cbb2e0
        protected override void OnAttach()
        {
            base.OnAttach();
            for (int i = 0; i < _inventories.Length; i++)
            {
                _inventories[i].InventoryChanged += OnInventoryChanged;
            }
            foreach (ArchitectPriceContainer priceContainer in _container.Prices)
            {
                priceContainer.PointerUpped += OnPricePointerUpped;
                priceContainer.PointerDowned += OnPricePointerDowned;
            }
            _container.SelfButton.onClick.AddListener(Select);
            _builderRequirementObserver.Attach();
            _builderRequirementObserver.Changed += OnRequirementChanged;
        }

        // PORTED_RVA: 0x4cbb8ec
        protected override void OnDetach()
        {
            base.OnDetach();
            for (int i = 0; i < _inventories.Length; i++)
            {
                _inventories[i].InventoryChanged -= OnInventoryChanged;
            }
            foreach (ArchitectPriceContainer priceContainer in _container.Prices)
            {
                priceContainer.PointerUpped -= OnPricePointerUpped;
                priceContainer.PointerDowned -= OnPricePointerDowned;
            }
            _container.SelfButton.onClick.RemoveListener(Select);
            _builderRequirementObserver.Changed -= OnRequirementChanged;
            _builderRequirementObserver.Detach();
        }

        // PORTED_RVA: 0x4cbbef8
        private void OnInventoryChanged(IInventories inventories)
        {
            _needUpdate = true;
        }

        // PORTED_RVA: 0x4cbbf04
        private void Update()
        {
            if (_needUpdate)
            {
                _needUpdate = false;
                UpdateView();
            }
        }

        // PORTED_RVA: 0x4cbbf18
        private void OnRequirementChanged(IRequirementObserver observer)
        {
            UpdateStates(_selectedBuilderItem.Item);
        }

        // PORTED_RVA: 0x4cbb28c
        private void UpdateView()
        {
            UpdateStates(_selectedBuilderItem.Item);
            UpdateRecipeView();
        }

        // PORTED_RVA: 0x4cbc1e4
        private void UpdateRecipeView()
        {
            if (!_container.RootGo.activeInHierarchy)
            {
                return;
            }

            int index = 0;
            foreach (KeyValuePair<string, IntPrivate> stack in _inventoryStacksPrice.Stacks)
            {
                int total = _inventories.Sum(inventory => inventory.GetStackAmount(stack.Key));
                if (index >= _container.Prices.Count)
                {
                    break;
                }
                _container.Prices[index].ResourceAmount.text = total.ToString();
                _container.Prices[index].ResourceAmountState.State = total < stack.Value.GetValue() ? 1 : 0;
                index++;
            }
        }

        // PORTED_RVA: 0x4cbbf64
        private void UpdateStates(BaseBuilderItemController builderItem)
        {
            bool isSelected = builderItem == this;
            bool isMaxBuilt = BuilderItemUtils.IsMaxBuilderItemsWasBuilt(Manager, _builderController, _buildingDescription);
            bool checkRequirement = BuilderItemUtils.CheckBuilderRequirement(Manager, StructureView);
            bool hasItem = BuilderItemUtils.CheckPlayerHasBuilderItem(Manager, _buildingDescription, _inventories);
            bool hasResources = BuilderItemUtils.CheckPlayerHasResourcesToBuild(Manager, _buildingDescription, _inventoryStacksPrice);
            bool isNewUnlocked = BuilderItemUtils.IsNewBuilderItemUnlocked(StructureView);

            _container.SetResourcesLayoutState(isSelected, hasItem, _inventoryStacksPrice.Stacks.Count());
            _container.SetInfoIconState(checkRequirement, hasItem, hasResources);
            _container.SetNewMaxState(checkRequirement, isNewUnlocked, isMaxBuilt);
            _container.SetSelectedBackgroundState(isSelected, hasItem, hasResources);
            _container.SetAvailabilityState(checkRequirement, isMaxBuilt);

            int totalAmount = _inventories.Sum(inv => inv.GetStacksById(_buildingDescription.Id).Sum(stack => stack.GetAmount()));
            _container.SetTotalAmount(totalAmount);
            _container.SelfButton.interactable = checkRequirement && !isMaxBuilt;
            CheckRectSizeChange();
        }

        // PORTED_RVA: 0x4cbc84c
        private void CheckRectSizeChange()
        {
            Vector2 size = ((RectTransform)CachedTransform).GetSize();
            if (_lastRectSize != (Vector3)size)
            {
                CallRectSizeChanged();
                _lastRectSize = size;
            }
        }

        // PORTED_RVA: 0x4cbc910
        protected override void OnBuilderItemSelected(BaseBuilderItemController builderItem)
        {
            if (builderItem == this)
            {
                BuilderItemUtils.UnlockBuilderItem(StructureView);
                Manager.Player.AddStateTrigger(_container.Id);
            }
            else
            {
                Manager.Player.RemoveStateTrigger(_container.Id);
            }
            UpdateStates(builderItem);
        }

        // PORTED_RVA: 0x4cbc9f8
        private void OnPricePointerUpped(ArchitectPriceContainer priceContainer)
        {
            _priceTooltipShowed = false;
            Manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4cbca28
        private void OnPricePointerDowned(ArchitectPriceContainer priceContainer, PointerEventData eventData)
        {
            _priceTooltipShowed = true;
            int targetIndex = _container.Prices.IndexOf(priceContainer);
            int index = 0;
            foreach (KeyValuePair<string, IntPrivate> stack in _inventoryStacksPrice.Stacks)
            {
                if (index == targetIndex)
                {
                    (Vector3 position, Vector3 offset) = GetTooltipOffset(CachedTransform);
                    InventoryStackView stackView = Manager.References.InventoryStackViews[stack.Key];
                    Manager.ModelView.TooltipModelView.ShowTooltip(stackView.Name, stackView.Description, position, offset);
                    break;
                }
                index++;
            }
        }

        // PORTED_RVA: 0x4cbd02c
        void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
        {
            Manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4cbd058
        void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
        {
            if (_priceTooltipShowed)
            {
                return;
            }

            (Vector3 position, Vector3 offset) = GetTooltipOffset(_container.transform);
            string caption = LocalizationManager.GetTermTranslation(StructureView.Name, true);
            string description = BuilderItemUtils.CheckBuilderRequirement(Manager, StructureView)
                ? LocalizationManager.GetTermTranslation(StructureView.Description, true)
                : StructureView.GetBlockReasonDescriptionLocalized(Manager.Player);
            Manager.ModelView.TooltipModelView.ShowTranslatedTooltip(caption, description, position, offset);
        }

        // PORTED_RVA: 0x4cbceec
        private static ValueTuple<Vector3, Vector3> GetTooltipOffset(Transform transform)
        {
            Vector3 position = transform.position;
            Rect rect = ((RectTransform)transform).rect;
            return new ValueTuple<Vector3, Vector3>(position, Vector3.up * (rect.height * 0.8f));
        }

        // PORTED_RVA: 0x4cbd200
        protected override void OnDispose()
        {
            if (_dataProvider != null)
            {
                Manager.Player.RemoveStateTrigger("builder_item_" + _dataProvider.SubsectionDataProvider.Description.Id);
            }
            Manager.Player.RemoveStateTrigger(_container.Id);
            Manager.ModelView.TooltipModelView.HideTooltip();
            _priceTooltipShowed = false;
            _container.ClearCommunicationsSlots();
            LdoePlayerPrefs.Save();
            _container.RootGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4cbd3b4
        public NewBuildPanelItemController()
        {
        }
    }
}
