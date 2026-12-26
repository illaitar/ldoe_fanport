// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BaseCollectionDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Collection;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.InventoryModels;
using Client.Helpers;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public abstract class BaseCollectionDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        protected BaseCollectionContainer _container;
        protected ICollectionCompleteFx _collectionCompleteFx;
        protected CollectionView _collectionView;
        protected IBuilding _building;
        private InventoryViewModel _inventoryViewModel;
        private InventoryButtonsHandler _buttonsHandler;
        private readonly List<string> _completedItem = new List<string>();
        private bool _isCompleted;
        private readonly List<IInventories> _attachedInventories = new List<IInventories>();

        // PORTED_RVA: 0x50203f0
        // PORTED_RVA: 0x50203f8
        public IBuildingCollection Collection { get; private set; }

        // PORTED_RVA: 0x5020400
        protected override void OnInit()
        {
            _inventoryViewModel = InventoryUiController.InventoryViewModel;
        }

        // PORTED_RVA: 0x502041c
        protected virtual bool CheckUse()
        {
            return Player.GlobalMapMovement.InsideHomeLocation || _collectionView.AlwaysAvailable;
        }

        // PORTED_RVA: 0x5020468
        protected override void OnShow()
        {
            _completedItem.Clear();
            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.FinalizeButton.Button.onClick.AddListener(OnFinalizeOrBuyClick);
            if (_container.AutofillButton != null)
            {
                _container.AutofillButton.Button.onClick.AddListener(OnAutofillClick);
            }
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            _container.Root.SetActive(true);

            Collection = GetParam<IBuildingCollection>("collection");
            _building = GetParam<IBuilding>("building");
            _collectionCompleteFx = GetParam<ICollectionCompleteFx>("complete_fx");
            _collectionView = Manager.References.CollectionViews[Collection.Description.Id];
            _container.SetupCollectionTitleView(_collectionView, Manager);

            List<BaseCollectionItemController> items = Collection.Description.Collections.Count == 6
                ? _container.ItemsCount6
                : _container.Items;

            int index = 0;
            foreach (KeyValuePair<string, IntPrivate> kvp in Collection.Description.Collections)
            {
                BaseCollectionItemController item = items[index];
                item.Init(Manager, _inventoryViewModel, Collection, kvp.Key, CheckUse());
                item.OnComplete += OnCollectionItemComplete;
                index++;
            }
            for (; index < items.Count; index++)
            {
                items[index].SetActive(false);
            }

            Collection.Built += CollectionOnBuilded;
            Collection.Completed += CollectionOnCompleted;

            foreach (CommonInventoriesContext context in Collection.Description.InventoriesGetter.GetInventories(Player))
            {
                context.Inventories.InventoryChanged += OnInventoryChanged;
                _attachedInventories.Add(context.Inventories);
            }

            _isCompleted = Collection.IsCompleted;
            _buttonsHandler = new InventoryButtonsHandler(Manager, SceneController, InventoryUiController);
            UpdateCollectionButtons();
        }

        // PORTED_RVA: 0x502165c
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateCollectionButtons();
        }

        // PORTED_RVA: 0x502166c
        protected virtual void UpdateCollectionButtons()
        {
            bool isBuilt = Collection.IsBuilt;
            bool canUse = CheckUse();
            bool hasShopPack = OfferHelper.ThereIsAvailableShopPack(Manager, Collection.Description.CompleteShopPackId);
            _container.FinalizeButton.ChangeInteractable(canUse && (isBuilt || hasShopPack));
            _container.SetupCollectionFinalizeButtonView(Collection.Description, _collectionView, isBuilt, hasShopPack);
            if (_container.AutofillButton != null)
            {
                _container.AutofillButton.Button.interactable = !isBuilt && canUse && BuilderCollectionFillerHelper.HasNeededStacks(Player, Collection);
            }
        }

        // PORTED_RVA: 0x5022274
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x502228c
        private void OnCollectionItemComplete(string itemId)
        {
            _completedItem.Add(itemId);
        }

        // PORTED_RVA: 0x5022338
        private void OnAutofillClick()
        {
            if (CheckUse() && !Collection.IsBuilt)
            {
                BuilderCollectionFillerHelper.AutoFillCollection(Player, Collection, Manager.ModelView.DialogsModel.OverlayDialogs);
            }
        }

        // PORTED_RVA: 0x50225f8
        private void OnFinalizeOrBuyClick()
        {
            if (Collection.IsBuilt)
            {
                OnFinalizeClick();
            }
            else
            {
                OnBuyClick();
            }
        }

        // PORTED_RVA: 0x50227c8
        private void OnFinalizeClick()
        {
            Arguments args = new Arguments();
            args.AddEntity("player", Manager.Player);
            args.AddEntity("location", Manager.LocationsManager.Current);
            if (CheckUse() && Collection.CheckToComplete(Manager.Player))
            {
                Collection.StartComplete(Manager.Player, args);
                Manager.AnalyticsManager.CollectionFinalize(Collection.Description.Id);
            }
            else
            {
                FailFinalizeCollection(args);
            }
        }

        // PORTED_RVA: 0x5022ae0
        private void OnBuyClick()
        {
            if (OfferHelper.ThereIsAvailableShopPack(Manager, Collection.Description.CompleteShopPackId))
            {
                Manager.ModelView.DialogsModel.PreinitializedDialogsModelView
                    .GetDialog<ShopDialogController>("shop")
                    .OpenShopPackDialog(Collection.Description.CompleteShopPackId, string.Empty, string.Empty, _building?.UId ?? string.Empty);
            }
        }

        // PORTED_RVA: 0x5022d28
        protected virtual void FailFinalizeCollection(Arguments args)
        {
            Collection.FailedTryToComplete(Manager.Player, args);
        }

        // PORTED_RVA: 0x5022dec
        protected void CollectionOnCompleted(IBuildingCollection collection)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5022e04
        protected virtual void CollectionOnBuilded(IBuildingCollection collection)
        {
            UpdateCollectionButtons();
        }

        // PORTED_RVA: 0x5022e14
        protected override void OnHide()
        {
            if (_collectionCompleteFx != null && Collection.IsCompleted && !_isCompleted)
            {
                _collectionCompleteFx.CompleteFx(Collection.IsCompleted, _completedItem.ToList());
            }
            _completedItem.Clear();
            _container.Root.SetActive(false);
            InnerDispose();
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x50230c0
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50230c8
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50230d0
        protected virtual void InnerDispose()
        {
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (Collection != null)
            {
                Collection.Built -= CollectionOnBuilded;
                Collection.Completed -= CollectionOnCompleted;
            }
            foreach (IInventories inventories in _attachedInventories)
            {
                inventories.InventoryChanged -= OnInventoryChanged;
            }
            _attachedInventories.Clear();
            if (_container != null)
            {
                foreach (BaseCollectionItemController item in _container.Items.Where(item => item != null))
                {
                    item.OnComplete -= OnCollectionItemComplete;
                    item.Dispose();
                }
                foreach (BaseCollectionItemController item in _container.ItemsCount6.Where(item => item != null))
                {
                    item.OnComplete -= OnCollectionItemComplete;
                    item.Dispose();
                }
                _container.FinalizeButton.Button.onClick.RemoveListener(OnFinalizeOrBuyClick);
                if (_container.AutofillButton != null)
                {
                    _container.AutofillButton.Button.onClick.RemoveListener(OnAutofillClick);
                }
                _container = null;
            }
        }

        // PORTED_RVA: 0x5023cec
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x5023cfc
        protected BaseCollectionDialog()
        {
        }
    }
}
