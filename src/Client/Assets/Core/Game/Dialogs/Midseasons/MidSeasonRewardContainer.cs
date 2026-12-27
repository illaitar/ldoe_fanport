// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.MidSeasonRewardContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Manager;
using Client.Game.Dialogs.OverlayDialogs.ZombieHunting;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Midseasons
{
    public class MidSeasonRewardContainer : MonoBehaviour
    {
        public Image Image;
        public CustomText DescriptionText;
        public CustomText PriceText;
        public Button OpenButton;
        public Button OpenBackgroundButton;
        [Space]
        public MidSeasonBestRewardContainer SpecialReward;
        [Space]
        public List<MidSeasonBestRewardContainer> BestRewardsContainers;
        [Space]
        public Animation Animation;
        public float WaitForAimation = 0.3f;

        // PORTED_RVA: 0x4fc02b0
        public void DrawSpecialReward(GameManager manager, ZombieHuntingSpecialRewardViewDescription viewDescription)
        {
            SpecialReward.SetActive(viewDescription.IsActive);
            SpecialReward.Icon.sprite = manager.LoadManager.GetSprite(viewDescription.SpriteId);
            SpecialReward.Count.text = viewDescription.Amount.Generate(manager.Player).ToString();
            SpecialReward.Description.Term = viewDescription.Description;
        }

        // PORTED_RVA: 0x4fc0424
        public void DrawRewards(GameManager manager, ShopPackViewDescription viewDescription)
        {
            ShopPackGuaranteedRewardsViewDescription guaranteedRewardsView = (ShopPackGuaranteedRewardsViewDescription)viewDescription;
            IList<int> rewardRarity = guaranteedRewardsView.RewardRarity;
            List<SingleRewardInfo> rewards = guaranteedRewardsView.ShowRewardViewDescription.GetRewardInfo(manager).GetInfo().ToList();
            for (int i = 0; i < BestRewardsContainers.Count; i++)
            {
                if (i >= rewards.Count)
                {
                    return;
                }

                MidSeasonBestRewardContainer container = BestRewardsContainers[i];
                SingleRewardInfo info = rewards[i];
                container.Icon.sprite = manager.LoadManager.GetSprite(info.SpriteId);
                container.RarityState.State = i < rewardRarity.Count ? rewardRarity[i] : 0;

                double amount = info.Amount;
                if (amount > 1.0)
                {
                    container.Count.text = amount.ToString();
                }

                container.Count.gameObject.SetSafeActive(amount > 1.0);
                bool hasNoWeaponModules = string.IsNullOrEmpty(info.WeaponSlotsDots);
                if (!hasNoWeaponModules)
                {
                    container.WeaponModules.text = info.WeaponSlotsDots;
                }

                container.WeaponModules.gameObject.SetSafeActive(amount <= 1.0 && !hasNoWeaponModules);
            }
        }

        // PORTED_RVA: 0x4fc082c
        public MidSeasonRewardContainer()
        {
        }
    }
}
