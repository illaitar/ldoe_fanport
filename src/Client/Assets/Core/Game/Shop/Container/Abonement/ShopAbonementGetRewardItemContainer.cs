// PORTED_CLASS: Assets.Core.Game.Shop.Container.Abonement.ShopAbonementGetRewardItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Shop.Containers.Packs.Dialogs;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Shop.Container.Abonement
{
    public class ShopAbonementGetRewardItemContainer : ShopPackDialogItemContainer
    {
        public GameObject BackgroundGo;
        public StateElementBase PremiumState;

        // PORTED_RVA: 0x49f94f0
        public void SetRewardType(RewardType rewardType)
        {
            if (PremiumState == null)
            {
                return;
            }

            PremiumState.State = rewardType switch
            {
                RewardType.Common => 0,
                RewardType.Premium => 1,
                RewardType.BluePrint => 2,
                RewardType.BluePrintBundle => 3,
                RewardType.Currency => 0,
                RewardType.RewardsBundle => 0,
                _ => throw new ArgumentOutOfRangeException(nameof(rewardType), rewardType, null),
            };
        }

        // PORTED_RVA: 0x49f95c8
        public ShopAbonementGetRewardItemContainer()
        {
        }
    }
}
