// PORTED_CLASS: Assets.Core.Any.CellInfoConsoleDisplayer
using System.Diagnostics;
using Assets.Core.Models.Recipe;
using UnityEngine;

namespace Assets.Core.Any
{
    public static class CellInfoConsoleDisplayer
    {
        // PORTED_RVA: 0x5317b20
        [Conditional("LDOE_DEVELOP")]
        public static void DisplayRecipeConsoleInfo(RecipeDescription recipeDescription)
        {
        }

        // PORTED_RVA: 0x5317b24
        [Conditional("LDOE_DEVELOP")]
        public static void DisplayInventoryCellItemName(string itemId)
        {
        }

        // PORTED_RVA: 0x5317b28
        [Conditional("LDOE_DEVELOP")]
        public static void DisplayCollectionCellItemName(string itemId)
        {
        }

        // PORTED_RVA: 0x5317b2c
        private static bool ControlPressed()
        {
            return Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
        }

        // PORTED_RVA: 0x5317b5c
        private static bool IsMobilePlatform()
        {
            return Application.isMobilePlatform;
        }
    }
}
