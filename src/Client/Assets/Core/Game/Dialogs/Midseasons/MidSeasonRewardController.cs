// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.MidSeasonRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Controllers.Gacha.DotaGacha.DataProvider;
using Assets.Core.Game.Shop.PriceInfo;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Midseasons
{
    public class MidSeasonRewardController : ControllerBase
    {
        [SerializeField]
        protected MidSeasonRewardContainer _container;
        private GameManager _manager;
        private MidSeasonRewardViewDescription _description;
        private string _dialogId;
        private IPriceInfo _priceInfo;
        private Coroutine _playAnimation;

        // PORTED_RVA: 0x4fc0840
        public void Init(GameManager manager, string dialogId)
        {
            _manager = manager;
            _dialogId = dialogId;
            _container.OpenButton.onClick.AddListener(OpenButtonClick);
            _container.OpenBackgroundButton.onClick.AddListener(OpenButtonClick);
        }

        // PORTED_RVA: 0x4fc0950
        public void Show(MidSeasonRewardViewDescription description)
        {
            _description = description;
            _priceInfo = FactoryManager.Factory.Build<IPriceInfo>(_description.Price.Type, _manager, _description.Price);
            _container.Image.sprite = _manager.LoadManager.GetSprite(_description.ImageId);
            _container.DescriptionText.text = LocalizationManager.GetTermTranslation(_description.DescriptionId);
            _container.PriceText.text = ((int)_priceInfo.Amount).ToString();
            _playAnimation = StartCoroutine(WaitForAnimation());
            _container.DrawSpecialReward(_manager, description.SpecialRewardView);
            if (_manager.References.ShopPacks[_description.ShopPackId] is ShopPackGuaranteedRewardsViewDescription guaranteedView)
            {
                _container.DrawRewards(_manager, guaranteedView);
            }
        }

        // PORTED_RVA: 0x4fc0db0
        private IEnumerator WaitForAnimation()
        {
            yield return new WaitForSeconds(_container.WaitForAimation);
            PlayAnimation();
            _playAnimation = null;
        }

        // PORTED_RVA: 0x4fc0e44
        private void PlayAnimation()
        {
            _container.Animation.Play();
        }

        // PORTED_RVA: 0x4fc0e68
        private void OpenButtonClick()
        {
            if (_description == null)
            {
                return;
            }

            _manager.ModelView.DialogsModel.HideOverlayDialog(_dialogId);
            if (!_manager.References.ShopPacks.TryGetValue(_description.ShopPackId, out ShopPackViewDescriptionBase packBase))
            {
                return;
            }

            ShopPackExternalItemViewDescription packDescription = (ShopPackExternalItemViewDescription)packBase;
            ShopGuaranteedGachaControllerProvider dataProvider = new ShopGuaranteedGachaControllerProvider(_manager, packDescription.ItemId);
            IDictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "gacha_id", packDescription.ItemId },
                { "data_provider", dataProvider },
                { "close_action", new Action(() => OnPackDialogClose(_manager, _description.PanelIndexOnShopHide)) }
            };
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop_guaranteed_rewards_gacha", dialogParams);
            _manager.AnalyticsManager.ShopPackEntered(packDescription.Id);
        }

        // PORTED_RVA: 0x4fc1124
        private void OnPackDialogClose(GameManager manager, int panelIndex)
        {
            IDictionary<string, object> param = new Dictionary<string, object>
            {
                { "content_id", "midseason_dialog" },
                { "panel_id", panelIndex }
            };
            manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("midseason_dialog", param));
        }

        // PORTED_RVA: 0x4fc12b8
        public override void Dispose()
        {
            _container.OpenButton.onClick.RemoveListener(OpenButtonClick);
            _container.OpenBackgroundButton.onClick.RemoveListener(OpenButtonClick);
            if (_playAnimation != null)
            {
                StopCoroutine(_playAnimation);
            }

            _playAnimation = null;
        }

        // PORTED_RVA: 0x4fc13c4
        public MidSeasonRewardController()
        {
        }
    }
}
