// PORTED_CLASS: LdoeClient.Models.Builder.BaseBuilderObjectModel
using System;
using LdoeClient.Models.Battle.Entities;
using Models.Maths;
using Models.Model.BuilderFurnitureState;
using Models.Model.FurnitureDescription;

namespace LdoeClient.Models.Builder
{
    public abstract class BaseBuilderObjectModel : IBuilderObjectModel
    {
        private readonly IFurnitureDescription _furnitureDescription;
        protected readonly IBuilderGridModel _builder;
        private int _state;
        private Int2 _pivotCellIndexes;
        private Int2 _modelCellIndexes;
        private IFurnitureEntityModel _holder;

        // PORTED_RVA: 0x89e3ef8
        public event Action PositionChanged;

        // PORTED_RVA: 0x89e4030
        public event Action StateChanged;

        // PORTED_RVA: 0x89e4168
        public event Action HolderSet;

        // PORTED_RVA: 0x89e42a0
        public event Action HolderCleared;

        // PORTED_RVA: 0x89e51bc
        public Int2 PivotCellIndexes
        {
            get => _pivotCellIndexes;
            // PORTED_RVA: 0x89e45b0
            set
            {
                _pivotCellIndexes = value;
                _modelCellIndexes = PivotToModelCellIndexes(value);
            }
        }

        // PORTED_RVA: 0x89e51c4
        public float Rotation => _furnitureDescription.CalculateLocalRotation(_state);

        // PORTED_RVA: 0x89e5270
        public Vector2D Position => _builder.GetCellCenterPosition(_pivotCellIndexes.x, _pivotCellIndexes.y);

        // PORTED_RVA: 0x89e5320
        public IFurnitureDescription FurnitureDescription => _furnitureDescription;

        // PORTED_RVA: 0x89e5328
        public Int2 ModelCellIndexes => _modelCellIndexes;

        // PORTED_RVA: 0x89e5330
        public int State => _state;

        // PORTED_RVA: 0x89e507c
        public IBuilderFurnitureStateDescription StateDescription => _furnitureDescription.States[_state];

        // PORTED_RVA: 0x89e5338
        public IFurnitureEntityModel Holder => _holder;

        // PORTED_RVA: 0x89e4c74
        public bool HasHolder => _holder != null;

        public abstract bool IsCanMove { get; }

        // PORTED_RVA: 0x89e43d8
        protected BaseBuilderObjectModel(IFurnitureDescription furnitureDescription, int state, IBuilderGridModel builder)
        {
            _furnitureDescription = furnitureDescription;
            _builder = builder;
            _state = state;
        }

        // PORTED_RVA: 0x89e442c
        public Int2 PivotToModelCellIndexes(Int2 indexes)
        {
            return ConvertPivotToModel(indexes, -1);
        }

        // PORTED_RVA: 0x89e4574
        public void SetPivotCellIndexes(Int2 indexes)
        {
            PivotCellIndexes = indexes;
            CallPositionChanged();
        }

        // PORTED_RVA: 0x89e45ec
        public void MoveTo(Int2 indexes)
        {
            SetPivotCellIndexes(indexes);
            if (!_furnitureDescription.CanBePlacedOnAnother)
            {
                return;
            }
            int oldState = _state;
            bool oldHasHolder = _holder != null;
            int sourceState = _holder != null ? _holder.BuilderComponentModel.State : -1;
            int targetState = -1;
            if (_builder.TryGetFurnitureEntityIndexByGridPosition(_furnitureDescription.Layer, indexes, out IBattleEntityContainer container))
            {
                IFurnitureEntityModel holder = container.Server<IFurnitureEntityModel>();
                if (holder.BuilderComponentModel.Description.CanHoldAnother)
                {
                    targetState = holder.BuilderComponentModel.State;
                    SetPivotCellIndexes(holder.BuilderComponentModel.Position);
                    SetHolder(holder);
                }
                else
                {
                    ClearHolder();
                }
            }
            else
            {
                ClearHolder();
            }
            int newState = CalculateState(oldState, oldHasHolder, HasHolder, sourceState, targetState);
            SetState(newState);
        }

        // PORTED_RVA: 0x89e4d14
        private int CalculateState(int oldState, bool oldHasHolder, bool newHasHolder, int sourceState, int targetState)
        {
            if (!oldHasHolder)
            {
                if (!newHasHolder)
                {
                    return oldState;
                }
                return _furnitureDescription.CalculateStateOnChangeFromGroundToFurniture(oldState, targetState);
            }
            if (!newHasHolder)
            {
                return _furnitureDescription.CalculateStateOnChangeFromFurnitureToGround(oldState, sourceState);
            }
            return _furnitureDescription.CalculateStateOnChangeFromFurnitureToFurniture(oldState, sourceState, targetState);
        }

        // PORTED_RVA: 0x89e4c84
        protected void SetHolder(IFurnitureEntityModel model)
        {
            _holder = model;
            HolderSet?.Invoke();
        }

        // PORTED_RVA: 0x89e4f44
        public void NextState()
        {
            SetState((_state + 1) % _furnitureDescription.States.Count);
        }

        // PORTED_RVA: 0x89e5074
        protected Int2 ModelToPivotCellIndexes(Int2 indexes)
        {
            return ConvertPivotToModel(indexes, 1);
        }

        // PORTED_RVA: 0x89e4434
        private Int2 ConvertPivotToModel(Int2 indexes, int sign)
        {
            Int2 size = StateDescription.Size;
            switch (_state)
            {
                case 0:
                    return new Int2(indexes.x, indexes.y);
                case 1:
                    return new Int2(indexes.x, indexes.y + (size.y - 1) * sign);
                case 2:
                    return new Int2(indexes.x + (size.x - 1) * sign, indexes.y + (size.y - 1) * sign);
                case 3:
                    return new Int2(indexes.x + (size.x - 1) * sign, indexes.y);
                default:
                    return new Int2(0, 0);
            }
        }

        // PORTED_RVA: 0x89e4f00
        protected void SetState(int value)
        {
            _state = value;
            _modelCellIndexes = PivotToModelCellIndexes(_pivotCellIndexes);
            CallStateChanged();
        }

        // PORTED_RVA: 0x89e4cbc
        protected void ClearHolder()
        {
            if (_holder != null)
            {
                _holder = null;
                HolderCleared?.Invoke();
                CallStateChanged();
            }
        }

        // PORTED_RVA: 0x89e51a0
        private void CallStateChanged()
        {
            StateChanged?.Invoke();
        }

        // PORTED_RVA: 0x89e45d0
        private void CallPositionChanged()
        {
            PositionChanged?.Invoke();
        }

        public abstract void AddListeners();

        public abstract void RemoveListeners();
    }
}
