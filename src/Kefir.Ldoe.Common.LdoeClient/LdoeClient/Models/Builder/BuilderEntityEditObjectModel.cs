// PORTED_CLASS: LdoeClient.Models.Builder.BuilderEntityEditObjectModel
using LdoeClient.Models.Battle.Entities;
using Models.Maths;

namespace LdoeClient.Models.Builder
{
    public class BuilderEntityEditObjectModel : BuilderEditObjectModel
    {
        // PORTED_RVA: 0x89e7e48
        public override bool IsSamePosition =>
            ModelCellIndexes == _model.BuilderComponentModel.Position
            && State == _model.BuilderComponentModel.State;

        // PORTED_RVA: 0x89e7ae4
        public BuilderEntityEditObjectModel(IFurnitureEntityModel model, Int2 indexes, int state, IBuilderGridModel builder)
            : base(model, model.BuilderComponentModel.Description, indexes, state, builder)
        {
        }

        // PORTED_RVA: 0x89e7c34
        protected override void InnerCancel()
        {
            SetState(_model.BuilderComponentModel.State);
            SetPivotCellIndexes(ModelToPivotCellIndexes(_model.BuilderComponentModel.Position));
            ClearHolder();
        }
    }
}
