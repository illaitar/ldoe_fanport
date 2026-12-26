// PORTED_CLASS: LdoeClient.Models.Builder.BuilderDraftObjectModel
using Models.Maths;
using Models.Model.FurnitureDescription;

namespace LdoeClient.Models.Builder
{
    public class BuilderDraftObjectModel : BaseBuilderObjectModel
    {
        // PORTED_RVA: 0x89e72c8
        public override bool IsCanMove => true;

        // PORTED_RVA: 0x89e7288
        public BuilderDraftObjectModel(IFurnitureDescription furnitureDescription, Int2 indexes, int state, IBuilderGridModel builder)
            : base(furnitureDescription, state, builder)
        {
            PivotCellIndexes = indexes;
        }

        // PORTED_RVA: 0x89e72d0
        public override void AddListeners()
        {
        }

        // PORTED_RVA: 0x89e72d4
        public override void RemoveListeners()
        {
        }
    }
}
