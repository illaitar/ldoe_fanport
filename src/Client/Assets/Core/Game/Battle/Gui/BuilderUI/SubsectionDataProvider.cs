// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.SubsectionDataProvider
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;

namespace Assets.Core.Game.Battle.Gui.BuilderUI
{
    public sealed class SubsectionDataProvider
    {
        // PORTED_RVA: 0x4ca51b0
        public ICategorySubsectionDescription Description { get; }

        // PORTED_RVA: 0x4ca51b8
        public BuilderItemsSortedCollection BuilderItemsData { get; }

        // PORTED_RVA: 0x4ca51c0
        public SubsectionDataProvider(ICategorySubsectionDescription description, BuilderItemsSortedCollection builderItemsData)
        {
            Description = description;
            BuilderItemsData = builderItemsData;
        }
    }
}
