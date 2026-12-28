// PORTED_CLASS: Core.Game.Shop.Controllers.Abonement.ShopAbonementGetRewardItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.Container.Abonement;
using Assets.Core.Game.Shop.Controllers.ShopPacks.Dialogs;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Extensions;

namespace Core.Game.Shop.Controllers.Abonement
{
    public class ShopAbonementGetRewardItemController : ShopPackDialogItemController
    {
        private ShopAbonementGetRewardItemContainer _container;

        // PORTED_RVA: 0x5c2007c
        public override void Init(GameManager manager, SingleRewardInfo singleRewardInfo, string itemName = default, bool hideTooltip = false)
        {
            base.Init(manager, singleRewardInfo, itemName, hideTooltip);
            _container = (ShopAbonementGetRewardItemContainer)Container;
            _container.BackgroundGo.SetActive(true);
            if (!string.IsNullOrEmpty(singleRewardInfo.CatRank))
            {
                _container.SetCatRank(singleRewardInfo.CatRank);
            }
            else
            {
                _container.SetRank(singleRewardInfo.Rank);
                _container.DisableCatRank();
            }

            _container.SetRewardType(singleRewardInfo.RewardType);
            SetElementalModifier(singleRewardInfo);
            if (_container.Animation != null)
            {
                _container.Animation.enabled = false;
                _container.Animation.enabled = true;
            }
        }

        // PORTED_RVA: 0x5c203bc
        public void SetPremiumState(int state)
        {
            if (_container.PremiumState != null)
            {
                _container.PremiumState.State = state;
            }
        }

        // PORTED_RVA: 0x5c2045c
        public void PrepareToAnimation()
        {
            _container.gameObject.SetSafeActive(true);
            _container.Icon.gameObject.SetActive(false);
            _container.BackgroundGo.SetActive(false);
            bool showCount = (_singleRewardInfo.ShowAmount && _singleRewardInfo.Amount > 1.0)
                || !string.IsNullOrEmpty(_singleRewardInfo.WeaponSlotsDots);
            _container.Count.gameObject.SetActive(showCount);
            if (_container.CountGradient != null)
            {
                _container.CountGradient.gameObject.SetActive(showCount);
            }

            _container.Count.alpha = 0f;
            _container.SetElementalModifierAlpha(0f);
            _container.SetRankAlpha(0f);
        }

        // PORTED_RVA: 0x5c20290
        private void SetElementalModifier(SingleRewardInfo singleRewardInfo)
        {
            WeaponStackSlotsHelper.GetElementalAttackViewDescription(_manager.References, singleRewardInfo.InventoryStack)
                .Draw(_container, _manager.LoadManager.GetSprite);
        }

        // PORTED_RVA: 0x5c205f8
        protected override void OnTurnOff()
        {
            _container.BackgroundGo.SetActive(false);
            _container.gameObject.SetSafeActive(false);
            base.OnTurnOff();
        }

        // PORTED_RVA: 0x5c2064c
        public ShopAbonementGetRewardItemController()
        {
        }
    }
}
