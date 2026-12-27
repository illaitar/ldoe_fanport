// PORTED_CLASS: Assets.Core.Game.Dialogs.SuperGame.SuperGameReward
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.SuperGame
{
    public class SuperGameReward : ControllerBase
    {
        [Space]
        public Image[] Coins;
        public Image Reward;
        public CustomText RewardAmount;
        [Space]
        public Sprite ActiveSprite;
        public Sprite InactiveSprite;

        // PORTED_RVA: 0x4ddb5ac
        public void Init(GameManager manager, string stackId, string rewardAmount)
        {
            SetOpenedCount(0);
            InventoryStackView stackView = manager.References.InventoryStackViews[stackId];
            Reward.sprite = manager.LoadManager.GetSprite(stackView.Sprite);
            Reward.SetNativeSize();
            bool hasAmount = !string.IsNullOrEmpty(rewardAmount);
            RewardAmount.gameObject.SetSafeActive(hasAmount);
            if (hasAmount)
            {
                RewardAmount.text = rewardAmount;
            }
        }

        // PORTED_RVA: 0x4ddbbb4
        public void SetOpenedCount(int count)
        {
            for (int i = 0; i < Coins.Length; i++)
            {
                Coins[i].sprite = i < count ? ActiveSprite : InactiveSprite;
            }
        }

        // PORTED_RVA: 0x4ddcc7c
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4ddcc80
        public SuperGameReward()
        {
        }
    }
}
