// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BikeSkinCollection.BikeSkinCollectionDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Wardrobe;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Transport;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.BikeSkinCollection
{
    public class BikeSkinCollectionDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        private BikeSkinCollectionContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private BuildingCollection _collection;
        private double _endTime;
        private CharacterSkinViewerController _characterViewer;

        // PORTED_RVA: 0x51601c0
        public override string DialogId => "bike_skin_collection";

        // PORTED_RVA: 0x5160200
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x5160218
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x516021c
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<BikeSkinCollectionContainer>("bike_skin_collection");
            _container.Root.SetActive(true);
            InventoryDialogOnShow(InventoryUiController);

            string collectionId = GetParam<string>("collection_id");
            _collection = Player.Collections.Get<BuildingCollection>(collectionId);

            int index = 0;
            foreach (KeyValuePair<string, IntPrivate> kvp in _collection.Description.Collections)
            {
                BikeSkinCollectionPriceItemController item = _container.Items[index];
                item.Container.CellGo.SetSafeActive(true);
                item.Init(Manager, kvp.Key);
                item.UpdateCount(_collection.Amounts[kvp.Key].GetValue(), kvp.Value.GetValue(), false);
                index++;
            }
            for (; index < _container.Items.Count; index++)
            {
                _container.Items[index].Container.CellGo.SetSafeActive(false);
            }

            string endTimeAmountId = GetParam<string>("end_time_amount_id");
            _endTime = Manager.References.Amounts[endTimeAmountId].Amount.Generate(Player);
            UpdateTimer();

            bool isBike = GetParam<bool>("is_bike", true);
            _container.ModelPreview.gameObject.SetSafeActive(isBike);
            _container.SkinPreviewerContainer.gameObject.SetSafeActive(!isBike);

            if (isBike)
            {
                string paintId = GetParam<string>("paint_id");
                Vector3 paintOffset = GetParam<IList<object>>("paint_offset").ToVector3();
                TransportModel motorcycle = Player.Transport.Get<TransportModel>("motorcycle");
                _container.ModelPreview.Init(Manager, motorcycle);
                _container.ModelPreview.SetPaint(paintId, false, paintOffset);
            }
            else
            {
                string skinId = GetParam<string>("skin_id");
                _characterViewer = new CharacterSkinViewerController(Manager);
                _characterViewer.Init(SceneController, _container.SkinPreviewerContainer);
                _characterViewer.DrawCharacter(Player.Character.Skins.GetSkin(skinId), true);
            }

            _container.StackDrop.Init(Manager, InventoryUiController, _collection.Description.Collections.Keys.ToList());
            _container.ClaimButton.interactable = !_collection.IsCompleted && _collection.IsBuilt;
            _buttonsHandler = new InventoryButtonsHandler(Manager, SceneController, InventoryUiController);
            Attach();
        }

        // PORTED_RVA: 0x51611d4
        private void UpdateTimer()
        {
            double remaining = _endTime - Manager.TsNow.Now;
            _container.Timer.text = Utils.TextHelper.ParsTimeWithoutSeconds(Math.Max(0, (int)remaining));
        }

        // PORTED_RVA: 0x51615d0
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryDialogOnHide(InventoryUiController);
            InnerDispose();
        }

        // PORTED_RVA: 0x5161938
        private void OnCollectionItemChanged(IBuildingCollection collection, string stackId, int oldAmount, int newAmount)
        {
            foreach (BikeSkinCollectionPriceItemController item in _container.Items)
            {
                if (item.StackId == stackId)
                {
                    item.UpdateCount(collection.Amounts[stackId].GetValue(), collection.Description.Collections[stackId].GetValue(), true);
                }
            }
        }

        // PORTED_RVA: 0x5161d54
        private void OnCompleted(IBuildingCollection collection)
        {
            _container.ClaimButton.interactable = false;
            CloseDialog();
        }

        // PORTED_RVA: 0x5161d90
        private void OnBuilt(IBuildingCollection collection)
        {
            _container.ClaimButton.interactable = true;
        }

        // PORTED_RVA: 0x5161db8
        private void OnDropStack(IInventoryCell cell)
        {
            if (_collection.CheckCollect(Player.Character.Inventories, cell.Stack))
            {
                _collection.Collect(Player.Character.Inventories, cell.Stack);
            }
        }

        // PORTED_RVA: 0x5161f34
        private void OnTick()
        {
            UpdateTimer();
        }

        // PORTED_RVA: 0x5161f38
        private void OnClaimClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (_collection.CheckToComplete(Player))
            {
                _collection.StartComplete(Player, new Arguments());
            }
        }

        // PORTED_RVA: 0x5162000
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5161300
        private void Attach()
        {
            _collection.CollectionItemChanged += OnCollectionItemChanged;
            _collection.Completed += OnCompleted;
            _collection.Built += OnBuilt;
            _container.StackDrop.OnDropStack += OnDropStack;
            Manager.ModelView.SecondsRate.OnTick += OnTick;
            _container.ClaimButton.onClick.AddListener(OnClaimClick);
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
        }

        // PORTED_RVA: 0x5162008
        private void Detach()
        {
            _collection.CollectionItemChanged -= OnCollectionItemChanged;
            _collection.Completed -= OnCompleted;
            _collection.Built -= OnBuilt;
            _container.StackDrop.OnDropStack -= OnDropStack;
            Manager.ModelView.SecondsRate.OnTick -= OnTick;
            _container.ClaimButton.onClick.RemoveListener(OnClaimClick);
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
        }

        // PORTED_RVA: 0x516171c
        private void InnerDispose()
        {
            Detach();
            _buttonsHandler?.Dispose();
            _buttonsHandler = null;
            _characterViewer?.Dispose();
            _characterViewer = null;
            if (_container)
            {
                _container.ModelPreview.Dispose();
                _container.StackDrop.Dispose();
                foreach (BikeSkinCollectionPriceItemController item in _container.Items)
                {
                    item.Dispose();
                }
                _container = null;
            }
        }

        // PORTED_RVA: 0x51622d8
        protected override void OnDispose()
        {
            if (InitedController)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x51622e8
        public BikeSkinCollectionDialog()
        {
        }
    }
}
