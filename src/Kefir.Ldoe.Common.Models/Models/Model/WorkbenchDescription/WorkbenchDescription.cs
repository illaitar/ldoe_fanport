// PORTED_CLASS: Models.Model.WorkbenchDescription.WorkbenchDescription
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Ecs.Resource;
using Models.Converter;
using Models.Model.DescribedLong;
using Models.Model.Inventory;
using Models.Model.WorkbenchRecipeDescription;

namespace Models.Model.WorkbenchDescription
{
    public class WorkbenchDescription : Identified, IWorkbenchDescription, IIdentified
    {
        private readonly IReadOnlyCollection<IWorkbenchRecipeDescription> _recipes;
        private readonly int _sourceSlotsCount;
        private readonly IConverterDescription _skipTimeConverter;
        private readonly IResourceDescription _skipResource;
        private readonly IInventoryDescription _sourceInventory;
        private readonly IInventoryDescription _resultInventory;
        private readonly ILongDescription _ts;

        // PORTED_RVA: 0x8b3063c
        public IReadOnlyCollection<IWorkbenchRecipeDescription> Recipes => _recipes;

        // PORTED_RVA: 0x8b30644
        public IConverterDescription SkipTimeConverter => _skipTimeConverter;

        // PORTED_RVA: 0x8b3064c
        public IInventoryDescription SourceInventory => _sourceInventory;

        // PORTED_RVA: 0x8b30654
        public IInventoryDescription ResultInventory => _resultInventory;

        // PORTED_RVA: 0x8b3065c
        public ILongDescription Ts => _ts;

        // PORTED_RVA: 0x8b2fbf8
        public WorkbenchDescription(IDescriptionReader reader)
            : base(reader.Id)
        {
            _recipes = reader.GetNode("recipes").AsCollection<IWorkbenchRecipeDescription>("workbench_recipes");
            _sourceSlotsCount = reader.GetNode("source_slots_count").AsInt();
            _skipTimeConverter = reader.GetNode("skip_time_converter").AsItem<IConverterDescription>("converters");
            _skipResource = reader.GetNode("skip_resource").AsItem<IResourceDescription>("resources");
            _sourceInventory = reader.GetNode("source_inventory").AsItem<IInventoryDescription>("inventories");
            _resultInventory = reader.GetNode("result_inventory").AsItem<IInventoryDescription>("inventories");
            _ts = reader.GetNode("ts").AsItem<ILongDescription>("longs");
        }
    }
}
