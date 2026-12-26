// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Bioreactor.BioreactorUpgradeCollectionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.Bioreactor.View;
using Assets.Core.Game.Dialogs.Inventory.Collection;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Bioreactor
{
    public sealed class BioreactorUpgradeCollectionController : IDisposable
    {
        private readonly GameManager _manager;
        private readonly BioreactorViewDescription _bioreactorView;
        private IBuildingCollection _collection;
        private CollectionView _collectionView;
        private BioreactorCollectionContainer _collectionContainer;
        private readonly List<IInventories> _attachedInventories;
        private bool _isInited;

        public bool IsShown { get; private set; }

        // PORTED_RVA: 0x515e664
        public IBuildingCollection Collection
        {
            get => _collection;
        }

        // PORTED_RVA: 0x5158d84
        public BioreactorUpgradeCollectionController(BioreactorViewDescription bioreactorView, GameManager manager)
        {
            _attachedInventories = new List<IInventories>();
            _bioreactorView = bioreactorView;
            _manager = manager;
        }

        // PORTED_RVA: 0x515abcc
        public void Init(BioreactorCollectionContainer collectionContainer, InventoryViewModel viewModel, int curLvl)
        {
            if (_isInited)
            {
                return;
            }

            _collectionContainer = collectionContainer;
            _isInited = true;

            _collection = _manager.Player.Collections.Get<IBuildingCollection>(_bioreactorView.UpgradeDescriptions[curLvl + 1].CollectionId);
            _collectionView = _manager.References.CollectionViews[_collection.Description.Id];

            int index = 0;
            foreach (string itemId in _collection.Description.Collections.Keys)
            {
                _collectionContainer.Items[index].SetActive(true);
                _collectionContainer.Items[index].Init(_manager, viewModel, _collection, itemId, _collectionView.AlwaysAvailable);
                index++;
            }

            for (; index < _collectionContainer.Items.Count; index++)
            {
                _collectionContainer.Items[index].SetActive(false);
            }

            _collectionContainer.SetupBlueprintIcon(_collectionView, _manager);
            _collectionContainer.SetupCollectionTitleView(_collectionView, _manager);
            _collectionContainer.FinalizeButton.Button.onClick.AddListener(OnFinalizeOrBuyClick);

            if (_collectionContainer.AutofillButton != null)
            {
                _collectionContainer.AutofillButton.Button.onClick.AddListener(OnAutofillClick);
            }

            _collection.Built += CollectionOnBuilded;
            _collection.Completed += CollectionOnCompleted;

            foreach (CommonInventoriesContext context in _collection.Description.InventoriesGetter.GetInventories(_manager.Player))
            {
                IInventories inventories = context.Inventories;
                inventories.InventoryChanged += OnInventoryChanged;
                _attachedInventories.Add(inventories);
            }

            UpdateCollectionButtons();
            Hide();
        }

        // PORTED_RVA: 0x515e8b0
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateCollectionButtons();
        }

        // PORTED_RVA: 0x515e684
        private void UpdateCollectionButtons()
        {
            bool isBuilt = _collection.IsBuilt;
            bool alwaysAvailable = _collectionView.AlwaysAvailable;
            bool hasShopPack = ThereIsAvailableCompleteShopPack();

            _collectionContainer.FinalizeButton.ChangeInteractable(alwaysAvailable && (isBuilt || hasShopPack));
            _collectionContainer.SetupCollectionFinalizeButtonView(_collection.Description, _collectionView, isBuilt, hasShopPack);

            if (_collectionContainer.AutofillButton != null)
            {
                bool canAutofill = !isBuilt && alwaysAvailable && BuilderCollectionFillerHelper.HasNeededStacks(_manager.Player, _collection);
                _collectionContainer.AutofillButton.Button.interactable = canAutofill;
            }
        }

        // PORTED_RVA: 0x515e8b4
        private bool ThereIsAvailableCompleteShopPack()
        {
            if (_manager.References.ShopPacks.TryGetValue(_collection.Description.CompleteShopPackId, out ShopPackViewDescriptionBase packBase)
                && packBase is ShopPackViewDescription packDescription)
            {
                PaymentDescription actualPayment = packDescription.PaymentDescription.GetActualPaymentDescription(_manager.Player);
                if (actualPayment is OfferPaymentDescription offerPayment)
                {
                    return offerPayment.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments);
                }

                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x515ebb8
        private void OnAutofillClick()
        {
            if (!_collectionView.AlwaysAvailable || _collection.IsBuilt)
            {
                return;
            }

            BuilderCollectionFillerHelper.AutoFillCollection(_manager.Player, _collection, _manager.ModelView.DialogsModel.OverlayDialogs);
        }

        // PORTED_RVA: 0x515a384
        public void Show()
        {
            if (!_isInited)
            {
                return;
            }

            _collectionContainer.Root.SetSafeActive(true);
            IsShown = true;
        }

        // PORTED_RVA: 0x515c930
        public void AddStack(IInventories inventories, IInventoryCell cell)
        {
            if (_collection.CheckCollect(inventories, cell.Stack))
            {
                _collection.Collect(inventories, cell.Stack);
            }
        }

        // PORTED_RVA: 0x515ecb4
        private void OnFinalizeOrBuyClick()
        {
            if (_collection.IsBuilt)
            {
                OnFinalizeClick();
                return;
            }

            if (ThereIsAvailableCompleteShopPack())
            {
                OnBuyClick();
            }
        }

        // PORTED_RVA: 0x515ed8c
        private void OnFinalizeClick()
        {
            if (!_collectionView.AlwaysAvailable || !_collection.CheckToComplete(_manager.Player))
            {
                return;
            }

            Arguments arguments = new Arguments();
            arguments.AddEntity("player", _manager.Player);
            arguments.AddEntity("location", _manager.LocationsManager.Current);
            string collectionId = _collection.Description.Id;
            _collection.StartComplete(_manager.Player, arguments);
            _manager.AnalyticsManager.CollectionFinalize(collectionId);
        }

        // PORTED_RVA: 0x515f098
        private void OnBuyClick()
        {
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView
                .GetDialog<ShopDialogController>("shop")
                .OpenShopPackDialog(_collection.Description.CompleteShopPackId, string.Empty, string.Empty, string.Empty);
        }

        // PORTED_RVA: 0x515f254
        private void CollectionOnCompleted(IBuildingCollection collection)
        {
            _collectionContainer.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x515f274
        private void CollectionOnBuilded(IBuildingCollection collection)
        {
            UpdateCollectionButtons();
        }

        // PORTED_RVA: 0x515e66c
        private bool CheckUse()
        {
            return _collectionView.AlwaysAvailable;
        }

        // PORTED_RVA: 0x515a30c
        public void Hide()
        {
            if (!_isInited)
            {
                return;
            }

            _collectionContainer.Root.SetActive(false);
            IsShown = false;
        }

        // PORTED_RVA: 0x515a5d0
        public void Dispose()
        {
            if (!_isInited)
            {
                return;
            }

            _isInited = false;
            if (_collection != null)
            {
                _collection.Built -= CollectionOnBuilded;
                _collection.Completed -= CollectionOnCompleted;
            }

            foreach (IInventories inventories in _attachedInventories)
            {
                inventories.InventoryChanged -= OnInventoryChanged;
            }

            _attachedInventories.Clear();
            if (_collectionContainer == null)
            {
                return;
            }

            _collectionContainer.FinalizeButton.Button.onClick.RemoveListener(OnFinalizeOrBuyClick);
            if (_collectionContainer.AutofillButton != null)
            {
                _collectionContainer.AutofillButton.Button.onClick.RemoveListener(OnAutofillClick);
            }

            foreach (BaseCollectionItemController item in _collectionContainer.Items)
            {
                item.Dispose();
            }

            _collectionContainer = null;
        }
    }
}
