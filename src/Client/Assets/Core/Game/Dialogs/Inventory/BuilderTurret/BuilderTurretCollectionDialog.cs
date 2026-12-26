// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BuilderTurret.BuilderTurretCollectionDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Content;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.BuilderTurret
{
    public class BuilderTurretCollectionDialog : BaseCollectionDialog
    {
        private TurretBuilding _turret;
        private BuilderTurretCollectionContainer _collectionContainer;

        // PORTED_RVA: 0x515336c
        public override string DialogId
        {
            get => "builder_turret_collection";
        }

        // PORTED_RVA: 0x5153bf8
        public BuilderTurretCollectionDialog()
        {
        }

        // PORTED_RVA: 0x51533ac
        protected override void OnShow()
        {
            _collectionContainer = InventoryUiController.Container.Get<BuilderTurretCollectionContainer>("builder_turret");
            _container = _collectionContainer;
            base.OnShow();
            _collectionContainer.PanelGo.SetActive(true);

            _turret = GetParam<TurretBuilding>("builder_turret");
            CollectionFurnitureBuildingDescription description = _turret.GetTypedDescription<CollectionFurnitureBuildingDescription>();
            if (!string.IsNullOrEmpty(description.ReplaceFurnitureId))
            {
                ContentView contentView = Manager.References.ContentViews[description.ReplaceFurnitureId];
                BuilderTurretViewDescription viewDescription = new BuilderTurretViewDescription(contentView.ParamsNode);
                _collectionContainer.AttackLabel.text = viewDescription.AdditionalAttackText;
                _collectionContainer.DurabilityLabel.text = viewDescription.AdditionalDurabilityText;
                _collectionContainer.TitleLabel.text = LocalizationManager.GetTermTranslation(viewDescription.UpgradeCaptionText, true, 0, true, false, null, null, true);
            }

            _collectionContainer.TurretImage.sprite = Manager.LoadManager.GetSprite(_collectionView.Sprite);
            _collectionContainer.TurretImageTransform.localScale = _collectionView.SpriteSize * Vector3.one;
            _collectionContainer.TurretImage.SetNativeSize();
            _collectionContainer.BackButton.onClick.AddListener(OnBackButtonClick);
        }

        // PORTED_RVA: 0x5153948
        protected override void OnHide()
        {
            base.OnHide();
            _collectionContainer.PanelGo.SetActive(false);
        }

        // PORTED_RVA: 0x515397c
        private void OnBackButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            Dictionary<string, object> param = new Dictionary<string, object>();
            param.Add("complete_fx", _collectionCompleteFx);
            param.Add("builder_turret", _turret);
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("builder_turret", param));
        }

        // PORTED_RVA: 0x5153b18
        protected override void InnerDispose()
        {
            if (_collectionContainer != null)
            {
                _collectionContainer.BackButton.onClick.RemoveListener(OnBackButtonClick);
            }

            base.InnerDispose();
        }
    }
}
