// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.JanitorContainer
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.Trader;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class JanitorContainer : MonoBehaviour
    {
        public GameObject Root;
        [SpaceAttribute]
        public StateGroup WindowState;
        [SpaceAttribute]
        public Image TitleIcon;
        public CustomText TitleLabel;
        [SpaceAttribute]
        public CustomText TraderMessageLabel;
        public StateGroup TopSeperatorGroup;
        [HeaderAttribute("Bottom Panel")]
        public StateGroup BottomState;
        public JanitorBuyController BuyController;
        public CustomText Timer;
        public Localize DescriptionLocalize;
        [HeaderAttribute("Recipes")]
        public Transform RecipeCellsContainer;
        public TraderRecipeCell RecipeCellPrefab;
        [HeaderAttribute("Rewards")]
        public Transform RewardCellsContainer;
        public TraderRewardCell RewardCellPrefab;
        [HeaderAttribute("Selector")]
        public Transform SelectorTransform;
        public Vector2 SelectorOffset;
        public Transform SelectorRootTransform;

        // PORTED_RVA: 0x5144538
        public JanitorContainer()
        {
        }
    }
}
