// PORTED_CLASS: Assets.Core.Manager.ModelViews.RecipeUnlockModelView
using System;

namespace Assets.Core.Manager.ModelViews
{
    public class RecipeUnlockModelView
    {
        // PORTED_RVA: 0x5846ad4
        // PORTED_RVA: 0x5846b70
        public event Action RecipeUnlocked;

        // PORTED_RVA: 0x5846c0c
        public void NotifyRecipeUnlocked()
        {
            RecipeUnlocked?.Invoke();
        }

        // PORTED_RVA: 0x583f894
        public RecipeUnlockModelView()
        {
        }
    }
}
