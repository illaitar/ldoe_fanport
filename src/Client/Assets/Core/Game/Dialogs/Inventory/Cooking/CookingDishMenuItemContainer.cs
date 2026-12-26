// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDishMenuItemContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDishMenuItemContainer : MonoBehaviour
    {
        public StateGroup SelectionStateGroup;
        public List<CookingDishMenuItemEntryContainer> CookingItems;

        // PORTED_RVA: 0x50ff404
        public CookingDishMenuItemContainer()
        {
        }
    }
}
