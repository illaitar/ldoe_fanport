// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.BunkerHardReputationContainer
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using Assets.Core.Game.Dialogs.Inventory.ReputationReward;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class BunkerHardReputationContainer : MonoBehaviour
    {
        [SpaceAttribute]
        public GameObject Root;
        [SpaceAttribute]
        public Image TitleIcon;
        public CustomText TitleLabel;
        [SpaceAttribute]
        public ReputationPriceStacksCollection ReputationPriceStacksCollection;
        [SpaceAttribute]
        public GameObject TraderPanel;
        public Image AvatarIcon;
        public CustomText MessageLabel;
        [SpaceAttribute]
        public Image PriceIcon;
        public CustomText PriceLabel;
        public CustomText PriceHintLabel;
        public GameObject PriceHintGo;
        public GameObject RewardHintGo;
        [SpaceAttribute]
        public StackDropController StackDropController;
        [SpaceAttribute]
        public ScaleAnimation ScaleAnimation;
        [SpaceAttribute]
        public GameObject GlowGo;
        public CustomText LevelAmountLabel;
        public CustomText ReputationCaptionLabel;
        public CustomText ReputationDescriptionLabel;
        public SpriteFeelAnimation ProgressBar;
        public CounterAnimation ProgressCounterAnimation;
        [SpaceAttribute]
        public ReputationPriceStack Reward;
        public Image ArrowIcon;
        [SpaceAttribute]
        public ButtonContainer RewardsListButton;
        public ButtonContainer TakeButton;
        [SpaceAttribute]
        public AlphaAnimation NotEnoughSpaceAnimation;
        [SpaceAttribute]
        public CustomText PointsAmountLabel;
        public CounterAnimation PointsCounterAnimation;
        [SpaceAttribute]
        public GameObject PointsPanelGo;
        [SpaceAttribute]
        public GameObject BunkerRewardsPanelGo;
        public GameObject BunkerButtonsPanelGo;
        [SpaceAttribute]
        public GameObject RewardsPanelGo;
        public GameObject ButtonsPanelGo;
        [SpaceAttribute]
        public ButtonContainer TakeRewardButton;
        [SpaceAttribute]
        public List<ReputationRewardController> RewardsList;
        [SpaceAttribute]
        public Transform HudPosition;

        // PORTED_RVA: 0x5143cb0
        public BunkerHardReputationContainer()
        {
        }
    }
}
