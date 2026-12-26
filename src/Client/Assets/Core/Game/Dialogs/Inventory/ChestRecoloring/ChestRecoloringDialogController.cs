// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ChestRecoloring.ChestRecoloringDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.PaintPatterns.View;
using Extensions;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.ChestRecoloring
{
    public class ChestRecoloringDialogController : YesNowNotifyDialog
    {
        [Space]
        public List<ChestColorButton> Colors;
        public List<PaintCellController> PricePaintList;
        public CustomText NotifyLabel;
        public GameObject CostRoot;
        private string _colorId;
        private string _currentColor;
        private ChestColorButton _currentButton;
        private BuilderChestController _controller;
        private Selection<ChestColorButton> _colorSelection;
        private ChestPaintViews _chestColors;

        // PORTED_RVA: 0x5151e34
        public void Setup(BuilderChestController controller)
        {
            _controller = controller;
            _colorSelection = new Selection<ChestColorButton>();
            _chestColors = new ChestPaintViews(_manager.References.ContentViews["chest_colors"].ParamsNode);
            _currentColor = controller.Chest.ColorId;
            _currentButton = null;

            Dictionary<string, IPrice> paintPrices = _controller.Chest.GetContainerDescription().PaintPrices;
            int index = 0;
            foreach (KeyValuePair<string, IPrice> pair in paintPrices)
            {
                ChestColorButton button = Colors[index];
                button.Init(pair.Key, _chestColors, _colorSelection);
                if (_currentColor == pair.Key)
                {
                    _currentButton = button;
                }

                index++;
            }

            foreach (PaintCellController paintCell in PricePaintList)
            {
                paintCell.Init(_manager);
            }

            if (_currentButton == null)
            {
                _currentButton = Colors[0];
            }

            for (int i = index; i < Colors.Count; i++)
            {
                Colors[i].Root.SetSafeActive(false);
            }

            _colorSelection.Selected += OnColorSelected;
            _colorSelection.Item = _currentButton;
        }

        // PORTED_RVA: 0x51524c8
        private void ActiveCost(bool state)
        {
            NotifyLabel.enabled = !state;
            CostRoot.SetSafeActive(state);
            ConfirmButton.interactable = state;
        }

        // PORTED_RVA: 0x5152520
        private void OnColorSelected(Selection<ChestColorButton> self, ChestColorButton oldItem, ChestColorButton newItem)
        {
            if (oldItem == newItem)
            {
                return;
            }

            if (oldItem != null)
            {
                oldItem.SetSelected(false);
            }

            newItem.SetSelected(true);
            bool different = _currentColor != newItem.Id;
            ActiveCost(different);
            if (different)
            {
                SelectColor(newItem.Id);
            }
        }

        // PORTED_RVA: 0x5152628
        private void SelectColor(string colorId)
        {
            _colorId = colorId;
            IContainerFurnitureBuildingDescription containerDesc = _controller.Chest.GetContainerDescription();
            IPrice price = containerDesc.PaintPrices[_colorId];
            ConfirmButton.interactable = price.Check(_manager.Player);

            ChestPaintView view = _chestColors[_colorId];
            CommonInventoriesContext[] contexts = _manager.References.InventoriesGetters[containerDesc.InventoriesGetterId]
                .InventoriesGetter
                .GetInventories(_manager.Player)
                .ToArray();

            for (int i = 0; i < PricePaintList.Count; i++)
            {
                PaintCellController cell = PricePaintList[i];
                if (i < view.Paints.Count)
                {
                    (string paintId, int required) = view.Paints[i];
                    int current = contexts.Sum(context => context.Inventories.GetStackAmount(paintId));
                    cell.Draw(paintId, current, required);
                }
                else
                {
                    cell.Hide();
                }
            }
        }

        // PORTED_RVA: 0x5152c14
        protected override void OnConfirmButtonClick()
        {
            if (!string.IsNullOrEmpty(_colorId))
            {
                _controller.Chest.BuyColor(_manager.Player, _colorId);
            }

            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x5152d04
        protected override void OnNativeReturn()
        {
            OnCancelClick();
        }

        // PORTED_RVA: 0x5152d14
        protected override void OnHide()
        {
            if (_colorSelection != null)
            {
                _colorSelection.Selected -= OnColorSelected;
            }

            foreach (ChestColorButton colorButton in Colors)
            {
                colorButton.Dispose();
            }

            base.OnHide();
        }

        // PORTED_RVA: 0x5152ecc
        public override void Dispose()
        {
            if (_colorSelection != null)
            {
                _colorSelection.Selected -= OnColorSelected;
            }

            foreach (ChestColorButton colorButton in Colors)
            {
                colorButton.Dispose();
            }

            foreach (PaintCellController paintCell in PricePaintList)
            {
                paintCell.Dispose();
            }

            base.Dispose();
        }

        // PORTED_RVA: 0x515318c
        public ChestRecoloringDialogController()
        {
        }
    }
}
