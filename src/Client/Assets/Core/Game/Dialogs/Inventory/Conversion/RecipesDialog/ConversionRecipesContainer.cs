// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog.ConversionRecipesContainer
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog
{
    public class ConversionRecipesContainer : MonoBehaviour
    {
        [SpaceAttribute]
        public RectTransform RootTransform;
        [SpaceAttribute]
        public Image TitleIcon;
        public CustomText TitleLabel;
        public ScrollRect Scroll;
        [SpaceAttribute]
        public List<RecipeItemController> RecipeItems;
        [SpaceAttribute]
        public Button ApplyRecipeButton;
        public Button ShopButton;
        public Button UpgradeButton;
        public StateElementBase ApplyButtonTermState;
        public StateElementBase ActionButtonState;
        public Localize TipTerm;
        [SpaceAttribute]
        public CustomText NotificationLabel;
        public CanvasGroup NotificationCanvasGroup;
        public TweenAnimation NotificationAnimation;
        [SpaceAttribute]
        public StateGroup TabGroupState;
        public List<Button> FilterTabButtons;
        public List<StateGroup> FilterTabStates;
        public CustomText AllTabLabel;
        public GameObject AllTabNewBadge;
        public CustomText AllTabNewCount;
        public List<CustomText> FilterTabLabels;
        public List<GameObject> FilterTabNewBadges;
        public List<CustomText> FilterTabNewCounts;
        public StateElementBase FavoritesEmptyState;
        public Button AllRecipesButton;

        // PORTED_RVA: 0x5136664
        public ConversionRecipesContainer()
        {
        }
    }
}
