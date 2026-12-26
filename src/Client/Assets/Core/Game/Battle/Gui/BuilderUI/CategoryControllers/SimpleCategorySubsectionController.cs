// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers.SimpleCategorySubsectionController
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers
{
    public sealed class SimpleCategorySubsectionController : BaseCategorySubsectionController
    {
        // PORTED_RVA: 0x4cb3fac
        public SimpleCategorySubsectionController(GameManager manager, BattleController battleController, ICategorySubsectionDescription categoryDescription, BuilderItemsSortedCollection categoryBuilderItemsData)
            : base(manager, battleController, categoryDescription, categoryBuilderItemsData)
        {
        }
    }
}
