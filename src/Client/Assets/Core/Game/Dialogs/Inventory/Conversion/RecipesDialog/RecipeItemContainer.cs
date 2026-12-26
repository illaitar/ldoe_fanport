// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog.RecipeItemContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog
{
    public class RecipeItemContainer : MonoBehaviour
    {
        [SpaceAttribute]
        public GameObject Root;
        [SpaceAttribute]
        public List<RecipeMaterialContainer> Materials;
        public RecipeMaterialContainer Result;
        public StateElementBase ResultLockState;
        [SpaceAttribute]
        public Image ItemResult;
        public Image ItemResultUnknown;
        public CustomText ItemResultName;
        public CustomText ItemResultCount;
        public GameObject CountGo;
        public StateElementBase LockState;
        public CustomText LockText;
        public StateElementBase ResultArrowState;
        [SpaceAttribute]
        public Button SelectButton;
        public StateElementBase SelectionState;
        public StateElementBase InputFilledState;
        [SpaceAttribute]
        public Button FavoriteButton;
        public StateElementBase FavoriteState;
        public StateElementBase NewMarkState;
        public StateElementBase CalendarEventState;
        [SpaceAttribute]
        public UIElementObject UIElementObject;

        // PORTED_RVA: 0x51405e8
        public RecipeItemContainer()
        {
        }
    }
}
