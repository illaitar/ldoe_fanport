// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.SingleModeController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.WeaponModules;
using Assets.Core.Models.WeaponModules.View;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods
{
    public class SingleModeController : ControllerBase
    {
        [SerializeField]
        private SingleModeContainer _container;
        private GameManager _manager;
        private WeaponModuleDescription _modeDescription;
        private BuildingCollection _collectionModel;
        private string _dialogId;
        private const int IconContentMode = 0;
        private const int VideoplayerContentMode = 1;

        // PORTED_RVA: 0x4dc1714
        public void Init(GameManager manager, string modeId, string dialogId, bool isShopActive = true)
        {
            _manager = manager;
            _dialogId = dialogId;
            WeaponModuleView view = _manager.References.WeaponModuleView[modeId];
            if (!string.IsNullOrEmpty(view.VideoView) && _manager.Player.References.VideoViews.TryGetValue(view.VideoView, out _))
            {
                _container.ContentModeStateGroup.State = VideoplayerContentMode;
            }
            else
            {
                _container.ContentModeStateGroup.State = IconContentMode;
                _container.IconMode.sprite = _manager.LoadManager.GetSprite(view.Icon);
                _container.IconMode.SetNativeSize();
            }

            DrawWeaponModStatsHelper.DrawStats(_manager, view, _container.Parameters, _container.GoodColor, _container.BadColor);
            _container.ModNameLabel.text = LocalizationManager.GetTermTranslation(view.Caption);
            _container.SkillDescriptionLabel.text = LocalizationManager.GetTermTranslation(view.Description);
            _container.ModuleDescriptionLabel.text = LocalizationManager.GetTermTranslation(view.ModuleDescription);
            _container.TipGo.SetSafeActive(false);
            _container.InfoPanelGo.SetSafeActive(true);
            _container.Root.SetSafeActive(true);
            if (!string.IsNullOrEmpty(view.PlayerCollectionId))
            {
                _collectionModel = manager.Player.Collections.Get<BuildingCollection>(view.PlayerCollectionId);
            }

            _modeDescription = _manager.References.WeaponModules[modeId];
            if (!isShopActive)
            {
                _container.BuyButton.gameObject.SetActive(false);
            }
            else
            {
                ModeCheckResult checkResult = CheckAvailable();
                if (checkResult == ModeCheckResult.Locked)
                {
                    _container.BuyButton.gameObject.SetActive(true);
                }
                else if (checkResult == ModeCheckResult.Available)
                {
                    _container.BuyButton.gameObject.SetActive(false);
                }
            }

            Attach();
        }

        // PORTED_RVA: 0x4dc5970
        public override void Dispose()
        {
            Detach();
            _container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4dc58d8
        private void Attach()
        {
            _container.BuyButton.onClick.AddListener(OnBuyClick);
        }

        // PORTED_RVA: 0x4dc599c
        private void Detach()
        {
            _container.BuyButton.onClick.RemoveListener(OnBuyClick);
        }

        // PORTED_RVA: 0x4dc5a34
        private void OnBuyClick()
        {
            DialogDescription dialog = _manager.References.Dialogs[_dialogId];
            string packId = dialog.Params.GetString("modules_shop_pack_name", "");
            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "pack_id", packId }
            };
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
        }

        // PORTED_RVA: 0x4dc56f0
        private ModeCheckResult CheckAvailable()
        {
            if (_modeDescription.Requirement.Check(_manager.Player))
            {
                return ModeCheckResult.Available;
            }

            return _collectionModel.Description.Requirement.Check(_manager.Player)
                ? ModeCheckResult.Uncompleted
                : ModeCheckResult.Locked;
        }

        // PORTED_RVA: 0x4dc5ba4
        public SingleModeController()
        {
        }
    }
}
