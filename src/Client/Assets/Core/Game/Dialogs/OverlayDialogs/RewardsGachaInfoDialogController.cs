// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardsGachaInfoDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Controllers.Gacha.DotaGacha.DataProvider;
using Assets.Core.Game.Shop.Gacha;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Shop.ShopGacha;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    [RequireComponent(typeof(RewardsGachaInfoContainer))]
    public class RewardsGachaInfoDialogController : ModalDialogController
    {
        [SerializeField]
        private RewardsGachaInfoContainer _container;

        private IList<RewardCell> _createdRewardCells;
        private const int RewardsLimitWithoutScroll = 9;

        // PORTED_RVA: 0x4f17230
        protected override void OnShow()
        {
            base.OnShow();
            if (GetParam("show_gacha_rewards", true))
            {
                UpdateByGacha();
            }
            else
            {
                UpdateByReward();
            }
        }

        // PORTED_RVA: 0x4f17660
        private void UpdateByReward()
        {
            string headerCaption = GetParam<string>("header_caption");
            string subHeaderCaption = GetParam<string>("sub_header_caption");
            _container.HeaderCaption.text = LocalizationManager.GetTermTranslation(headerCaption);
            if (!string.IsNullOrEmpty(subHeaderCaption))
            {
                _container.SubHeaderCaption.Term = subHeaderCaption;
            }

            IDictionary<string, object> rewardNode = GetParam("reward", Consts.EmptyNode);
            IReward reward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", ""), rewardNode);
            IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, _manager, reward);
            _createdRewardCells = RewardsDrawer.CreateAndDrawRewards<RewardCell>(
                _manager,
                rewardInfo.GetInfo(),
                _container.RewardsRoot,
                new Left<string, GameObject>("prefab_GachaInfoItemCell"));
        }

        // PORTED_RVA: 0x4f172c8
        private void UpdateByGacha()
        {
            string gachaId = GetParam<string>("gacha");
            ShopDotaGachaControllerProvider dataProvider = new ShopDotaGachaControllerProvider(_manager, gachaId);
            _container.HeaderCaption.text = LocalizationManager.GetTermTranslation(dataProvider.GachaViewDescription.Name);

            IShopDotaGacha gachaModel = _manager.Player.ShopDotaGachas[gachaId];
            IEnumerable<SingleRewardInfo> rewardInfos = gachaModel is ShopGuaranteedRewardsGacha
                ? GachaHelper.GetPossibleRewardsInfo(_manager, dataProvider, "")
                : GetDotaGachaPossibleRewardInfos(dataProvider);

            _createdRewardCells = RewardsDrawer.CreateAndDrawRewards<RewardCell>(
                _manager,
                rewardInfos,
                _container.RewardsRoot,
                new Left<string, GameObject>("prefab_GachaInfoItemCell"));
            _container.RewardsScroll.vertical = _createdRewardCells.Count > RewardsLimitWithoutScroll;
        }

        // PORTED_RVA: 0x4f17b24
        private IEnumerable<SingleRewardInfo> GetDotaGachaPossibleRewardInfos(ShopDotaGachaControllerProvider dataProvider)
        {
            List<SingleRewardInfo> result = new List<SingleRewardInfo>(dataProvider.MainRewardsInfo);
            result.AddRange(dataProvider.AdditionalRewardsInfo);
            UpdateGachaRewardsRarity(dataProvider, result);
            return result;
        }

        // PORTED_RVA: 0x4f17bd4
        private static void UpdateGachaRewardsRarity(ShopDotaGachaControllerProvider dataProvider, List<SingleRewardInfo> rewardInfos)
        {
            foreach (ShopDotaGachaRarityGroupViewDescription group in dataProvider.GachaViewDescription.RarityGroups.Values)
            {
                foreach (int index in group.RewardsIndexes)
                {
                    rewardInfos[index].SetRarity(group.RarityState);
                }
            }
        }

        // PORTED_RVA: 0x4f17f1c
        private void InnerDispose()
        {
            if (_createdRewardCells == null)
            {
                return;
            }

            foreach (RewardCell cell in _createdRewardCells)
            {
                cell.Dispose();
                UnityEngine.Object.Destroy(cell.gameObject);
            }

            _createdRewardCells.Clear();
        }

        // PORTED_RVA: 0x4f182a0
        protected override void OnHide()
        {
            base.OnHide();
            InnerDispose();
        }

        // PORTED_RVA: 0x4f182bc
        protected override void OnDispose()
        {
            base.OnDispose();
            InnerDispose();
        }

        // PORTED_RVA: 0x4f182d8
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f182e0
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f18374
        public RewardsGachaInfoDialogController()
        {
        }
    }
}
