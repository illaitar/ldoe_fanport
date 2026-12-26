// PORTED_CLASS: Assets.Core.Game.Dialogs.ActionPayDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Generator.Containers;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.Generator;

namespace Assets.Core.Game.Dialogs
{
    public class ActionPayDialogController : YesNowNotifyDialog
    {
        public List<BunkerGeneratorPriceCellController> CellControllers;
        private ObjectPriceViews _priceViews;

        // PORTED_RVA: 0x4d1b244
        public void Setup(ObjectPriceViews priceViews)
        {
            _priceViews = priceViews;
        }

        // PORTED_RVA: 0x4d1b24c
        protected override void OnShow()
        {
            foreach (BunkerGeneratorPriceCellController cellController in CellControllers)
            {
                cellController.Container.Cell.SetActive(false);
            }

            bool allRequired = true;
            for (int i = 0; i < _priceViews.StacksPrice.Count; i++)
            {
                BunkerGeneratorPriceCellController cellController = CellControllers[i];
                cellController.Container.Cell.SetActive(true);
                cellController.Init(_manager, _priceViews.StacksPrice[i]);
                allRequired &= cellController.CheckRequired(_manager.Player);
            }

            ConfirmButton.interactable = allRequired;

            for (int i = 0; i < _priceViews.StacksPrice.Count; i++)
            {
                CellControllers[i].Show(_manager.Player);
            }
        }

        // PORTED_RVA: 0x4d1b538
        protected override void OnHide()
        {
            ClearCells();
        }

        // PORTED_RVA: 0x4d1b53c
        private void ClearCells()
        {
            foreach (BunkerGeneratorPriceCellController cellController in CellControllers)
            {
                cellController.Dispose();
            }
        }

        // PORTED_RVA: 0x4d1b670
        public override void Dispose()
        {
            ClearCells();
            base.Dispose();
        }

        // PORTED_RVA: 0x4d1b68c
        public ActionPayDialogController()
        {
        }
    }
}
