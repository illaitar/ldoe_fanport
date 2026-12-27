// PORTED_CLASS: Assets.Core.Game.Dialogs.BattlerGarage.Collection.CollectionItem.BattlerTransportCollectionItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.Transport.Data;
using UnityEngine;
using UnityEngine.EventSystems;

using Extensions;

namespace Assets.Core.Game.Dialogs.BattlerGarage.Collection.CollectionItem
{
    public class BattlerTransportCollectionItemController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private BattlerTransportCollectionItemContainer _container;
        private GameManager _manager;
        private IBuildingCollection _collection;
        private string _stackId;
        private BattlerTransportViewModel _battlerGarageViewModel;
        private List<IInventories> _attachedInventories;
        private CollectionItemHudController _itemHudController;

        // PORTED_RVA: 0x52b1410
        public void Init(GameManager manager, BattlerTransportViewModel barracksMercenaryViewModel)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _battlerGarageViewModel = barracksMercenaryViewModel;
            _itemHudController = new CollectionItemHudController(_manager, _container.ScaleAnimation, _container.RootTransform);
            _itemHudController.Activate();
            _container.PlusButton.onClick.AddListener(OnPlusButtonClick);
        }

        // PORTED_RVA: 0x52b30f8
        public void UpdateCollection(IBuildingCollection collection, string collectionKey)
        {
            _collection = collection;
            _stackId = collectionKey;
            _container.Root.SetSafeActive(true);
            _itemHudController.UpdateCollection(_collection, _stackId);
            InnerUpdateView(_collection, _stackId);
            UpdatePlusButton();
            AttachInventories();
        }

        // PORTED_RVA: 0x52b4864
        private void AttachInventories()
        {
            DetachInventories();
            _attachedInventories ??= new List<IInventories>();
            foreach (CommonInventoriesContext context in _collection.Description.InventoriesGetter.GetInventories(_manager.Player))
            {
                IInventories inventories = context.Inventories;
                _attachedInventories.Add(inventories);
                inventories.InventoryChanged += OnInventoriesChanged;
            }
        }

        // PORTED_RVA: 0x52b4634
        private void DetachInventories()
        {
            if (_attachedInventories == null)
            {
                return;
            }

            foreach (IInventories inventories in _attachedInventories)
            {
                inventories.InventoryChanged -= OnInventoriesChanged;
            }

            _attachedInventories.Clear();
        }

        // PORTED_RVA: 0x52b32c8
        public void UpdateView()
        {
            if (_collection == null || string.IsNullOrEmpty(_stackId))
            {
                return;
            }

            InnerUpdateView(_collection, _stackId);
        }

        // PORTED_RVA: 0x52b3090
        public void ResetCollectionView()
        {
            _collection = null;
            _stackId = string.Empty;
            _container.Root.SetSafeActive(false);
            DetachInventories();
        }

        // PORTED_RVA: 0x52b4e38
        public void OnPointerDown(PointerEventData eventData)
        {
            InventoryStackView stackView = _manager.References.InventoryStackViews[_stackId];
            RectTransform rt = (RectTransform)transform;
            _manager.ModelView.TooltipModelView.ShowTooltip(
                stackView.Name,
                stackView.Description,
                transform.position,
                Vector3.up * (rt.rect.height * 0.5f));
        }

        // PORTED_RVA: 0x52b4ff4
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x52b41a0
        private void InnerUpdateView(IBuildingCollection collection, string stackId)
        {
            int current = collection.Amounts[stackId].GetValue();
            int max = collection.Description.Collections[stackId].GetValue();
            _container.MaxAmount.text = "/" + max.ToString();
            _container.CurrentAmount.text = current.ToString();
            _container.State.State = collection.CheckItemIsBuilt(stackId) ? 1 : 0;
            InventoryStackView stackView = _manager.References.InventoryStackViews[stackId];
            _container.Icon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
        }

        // PORTED_RVA: 0x52b5020
        private void OnInventoriesChanged(IInventories inventories)
        {
            UpdatePlusButton();
        }

        // PORTED_RVA: 0x52b45bc
        private void UpdatePlusButton()
        {
            if (_collection == null || string.IsNullOrEmpty(_stackId))
            {
                return;
            }

            _container.PlusButton.interactable = BuilderCollectionFillerHelper.HasNeededStack(_manager.Player, _collection, _stackId);
        }

        // PORTED_RVA: 0x52b5024
        private void OnPlusButtonClick()
        {
            if (_collection == null || string.IsNullOrEmpty(_stackId))
            {
                return;
            }

            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            IEither<IValue, IBattlerTransport> transport = _manager.Player.NewMercenaries.Transports.Get(_battlerGarageViewModel.TransportSelection.Item.Id);
            if (transport.IsLeft)
            {
                return;
            }

            BuilderCollectionFillerHelper.FillCollectionItemOnAmount(_manager.Player, _collection, _stackId, 1);
        }

        // PORTED_RVA: 0x52b5198
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _manager.ModelView.TooltipModelView.HideTooltip();
            _itemHudController.Deactivate();
            _container.PlusButton.onClick.RemoveListener(OnPlusButtonClick);
            DetachInventories();
        }

        // PORTED_RVA: 0x52b5288
        public BattlerTransportCollectionItemController()
        {
        }
    }
}
