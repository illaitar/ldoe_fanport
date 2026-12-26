// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview.SyncGachaPreviewDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview.Controllers;
using Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview.Views;
using Assets.Core.Game.Shop.Controllers.Gacha.DotaGacha;
using Assets.Core.Sync.GlobalMap.Dialogs;
using I2.Loc;
using Models.Model.Gacha;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview
{
    public class SyncGachaPreviewDialog : SyncModalDialogController
    {
        [Space]
        [SerializeField]
        private List<SyncGachaItemView> _items;

        [SerializeField]
        private ShopDotaGachaDiceController _dice;

        [SerializeField]
        private CustomText _headerLabel;

        [SerializeField]
        private CustomText _descriptionLabel;

        private IGachaDescription _gacha;
        private SyncGachaItemsController _gachaItemsController;

        // PORTED_RVA: 0x4f2a6e0
        public SyncGachaPreviewDialog Setup(IGachaDescription gacha)
        {
            _gacha = gacha;
            return this;
        }

        // PORTED_RVA: 0x4f2a700
        protected override void CreateControllers()
        {
            var gachaView = _manager.References.SyncGachaViewDescriptions[_gacha.Id];
            _gachaItemsController = new SyncGachaItemsController(_manager, _items, _gacha, _manager.References, _manager.ModelView.TooltipModelView, _manager.LoadManager);
            _headerLabel.SetText(LocalizationManager.GetTermTranslation(gachaView.Name));
            _descriptionLabel.text = LocalizationManager.GetTermTranslation(gachaView.Description);
        }

        // PORTED_RVA: 0x4f2b6cc
        protected override void Activate()
        {
            _gachaItemsController.Activate();
            var gachaView = _manager.References.SyncGachaViewDescriptions[_gacha.Id];
            _dice.Init(_manager, gachaView);
        }

        // PORTED_RVA: 0x4f2b7e8
        protected override void Deactivate()
        {
            _gachaItemsController.Deactivate();
            _dice.Dispose();
        }

        // PORTED_RVA: 0x4f2b820
        public SyncGachaPreviewDialog()
        {
        }
    }
}
