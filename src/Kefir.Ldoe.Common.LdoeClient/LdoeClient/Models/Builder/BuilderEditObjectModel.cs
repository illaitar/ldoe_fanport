// PORTED_CLASS: LdoeClient.Models.Builder.BuilderEditObjectModel
using System;
using LdoeClient.Models.Battle.Entities;
using Models.Maths;
using Models.Model.FurnitureDescription;

namespace LdoeClient.Models.Builder
{
    public abstract class BuilderEditObjectModel : BaseBuilderObjectModel
    {
        protected readonly IFurnitureEntityModel _model;
        private bool _isEditMode;

        // PORTED_RVA: 0x89e72d8
        public event Action<bool> EditModeChanged;

        // PORTED_RVA: 0x89e74d4
        private bool IsEditMode
        {
            set
            {
                if (_isEditMode != value)
                {
                    _isEditMode = value;
                    EditModeChanged?.Invoke(value);
                }
            }
        }

        // PORTED_RVA: 0x89e7558
        public string EntityId => _model.Id;

        // PORTED_RVA: 0x89e75f8
        public override bool IsCanMove => _isEditMode;

        public abstract bool IsSamePosition { get; }

        // PORTED_RVA: 0x89e7600
        public IFurnitureEntityModel Model => _model;

        // PORTED_RVA: 0x89e7438
        protected BuilderEditObjectModel(IFurnitureEntityModel model, IFurnitureDescription description, Int2 indexes, int state, IBuilderGridModel builder)
            : base(description, state, builder)
        {
            _model = model;
            _isEditMode = false;
            PivotCellIndexes = ModelToPivotCellIndexes(indexes);
        }

        // PORTED_RVA: 0x89e74a4
        public void Edit()
        {
            IsEditMode = true;
        }

        // PORTED_RVA: 0x89e7508
        public void Cancel()
        {
            IsEditMode = false;
            InnerCancel();
        }

        protected abstract void InnerCancel();

        // PORTED_RVA: 0x89e7550
        private void OnStateChanged(IBuilderComponentModel model)
        {
            Cancel();
        }

        // PORTED_RVA: 0x89e7554
        private void OnPositionChanged(IBuilderComponentModel model)
        {
            Cancel();
        }

        // PORTED_RVA: 0x89e7608
        public override void AddListeners()
        {
            _model.BuilderComponentModel.StateChanged += OnStateChanged;
            _model.BuilderComponentModel.PositionChanged += OnPositionChanged;
        }

        // PORTED_RVA: 0x89e7874
        public override void RemoveListeners()
        {
            _model.BuilderComponentModel.StateChanged -= OnStateChanged;
            _model.BuilderComponentModel.PositionChanged -= OnPositionChanged;
        }
    }
}
