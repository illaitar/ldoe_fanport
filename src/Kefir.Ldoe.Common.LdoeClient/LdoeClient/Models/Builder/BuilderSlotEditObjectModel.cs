// PORTED_CLASS: LdoeClient.Models.Builder.BuilderSlotEditObjectModel
using LdoeClient.Models.Battle.Entities;
using Models.Maths;

namespace LdoeClient.Models.Builder
{
    public class BuilderSlotEditObjectModel : BuilderEditObjectModel
    {
        // PORTED_RVA: 0x89f1f18
        public override bool IsSamePosition =>
            Holder != null
            && Holder.Id == _model.Id
            && _model.BuilderComponentModel.SlotState == State;

        // PORTED_RVA: 0x89ee950
        public BuilderSlotEditObjectModel(IFurnitureEntityModel model, Int2 indexes, int state, IBuilderGridModel builder)
            : base(model, model.BuilderComponentModel.Slot, indexes, state, builder)
        {
            SetHolder(model);
        }

        // PORTED_RVA: 0x89f1ce0
        protected override void InnerCancel()
        {
            SetPivotCellIndexes(ModelToPivotCellIndexes(_model.BuilderComponentModel.Position));
            SetHolder(_model);
            SetState(_model.BuilderComponentModel.SlotState);
        }

        // PORTED_RVA: 0x89f213c
        private void OnSlotStateChanged(IBuilderComponentModel obj)
        {
            Cancel();
        }

        // PORTED_RVA: 0x89f2140
        public override void AddListeners()
        {
            base.AddListeners();
            _model.BuilderComponentModel.SlotStateChanged += OnSlotStateChanged;
        }

        // PORTED_RVA: 0x89f22b4
        public override void RemoveListeners()
        {
            base.RemoveListeners();
            _model.BuilderComponentModel.SlotStateChanged -= OnSlotStateChanged;
        }
    }
}
