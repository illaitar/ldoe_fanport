// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.BlackMarketBuyItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.PriceInfo;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class BlackMarketBuyItem : YesNowNotifyDialog
    {
        [SerializeField]
        private CustomText _title;

        [SerializeField]
        private CustomText _description;

        [SerializeField]
        private CustomText _priceText;

        [SerializeField]
        private Image _item;

        [SerializeField]
        private Image _currency;

        [SerializeField]
        private GameObject _itemsCount;

        private IActionDescription _buyItemAction;
        private Arguments _arguments;

        // PORTED_RVA: 0x4f0c650
        // PORTED_RVA: 0x4f0c6ec
        private event Action _actionDone;

        // PORTED_RVA: 0x4f0c788
        protected override void OnInit()
        {
            base.OnInit();
            _arguments = new Arguments();
            _arguments.AddEntity("player", _manager.Player);
            _arguments.Set<IEntity>("location", _manager.LocationsManager.Current);
        }

        // PORTED_RVA: 0x4f0c874
        public void AddOnActionDone(Action action)
        {
            _actionDone += action;
        }

        // PORTED_RVA: 0x4f0c878
        protected override void OnSetupParams()
        {
            string actionId = GetParam<string>("buy_item_action_id");
            _buyItemAction = _manager.References.Actions[actionId];
        }

        // PORTED_RVA: 0x4f0c93c
        protected override void OnShow()
        {
            IPriceInfo priceInfo = FactoryManager.Factory.Build<IPriceInfo>(_buyItemAction.Price.Type, _manager, _buyItemAction.Price);
            IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(_buyItemAction.Reward.Type, _manager, _buyItemAction.Reward);
            SingleRewardInfo singleRewardInfo = RewardInfoCalculator.GetInfo(rewardInfo).First();
            _title.text = LocalizationManager.GetTermTranslation(singleRewardInfo.Name, true);
            _description.text = LocalizationManager.GetTermTranslation(singleRewardInfo.Description, true);
            _priceText.text = ((int)priceInfo.Amount).ToString();
            _item.sprite = _manager.LoadManager.GetSprite(singleRewardInfo.SpriteId);
            _currency.sprite = _manager.LoadManager.GetSprite(priceInfo.SpriteId);
            ConfirmButton.interactable = _buyItemAction.Check(_manager.Player, _arguments);
            _itemsCount.SetSafeActive(false);
            AddOnConfirm(OnClick);
        }

        // PORTED_RVA: 0x4f0d14c
        private void OnClick(bool clickResult)
        {
            if (clickResult && _buyItemAction.Check(_manager.Player, _arguments))
            {
                _buyItemAction.Make(_manager.Player, _arguments);
                _actionDone?.Invoke();
            }

            _actionDone = null;
        }

        // PORTED_RVA: 0x4f0d2d0
        public BlackMarketBuyItem()
        {
        }
    }
}
