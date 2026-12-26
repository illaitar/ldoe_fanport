// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers.SimpleCategorySubsectionsCollectionController
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers
{
    public sealed class SimpleCategorySubsectionsCollectionController : BaseCategorySubsectionsCollectionController
    {
        // PORTED_RVA: 0x4cb3fb0
        public SimpleCategorySubsectionsCollectionController(GameManager manager, BattleController battleController, IList<ICategorySubsectionDescription> subsectionDescriptions, BuilderItemsSortedCollection categoryBuilderItemsData)
            : base(manager, battleController, subsectionDescriptions, categoryBuilderItemsData)
        {
        }
    }
}
