// PORTED_CLASS: LdoeClient.Models.Builder.BuilderComponentModel
using System;
using Framework.Legacy.Ecs.Model;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Maths;
using Models.Model.BuilderFurnitureState;
using Models.Model.FurnitureDescription;

namespace LdoeClient.Models.Builder
{
    public class BuilderComponentModel : FieldsModel, IListener, IBuilderComponentModel
    {
#pragma warning disable 0649
        private Action<IBuilderComponentModel> RemoveFlagChanged;
#pragma warning restore 0649
        private readonly ISelectedModel<IFurnitureDescription> _description;
        private readonly Int2Field _builderPositionField;
        private readonly IIntField _builderStateField;
        private readonly SelectedField<IFurnitureDescription> _slot;
        private readonly IBoolField _removeFlag;
        private readonly string _id;
        private readonly IntField _slotState;

        // PORTED_RVA: 0x89e59c0
        public event Action<IBuilderComponentModel> PositionChanged;

        // PORTED_RVA: 0x89e5b20
        public event Action<IBuilderComponentModel> StateChanged;

        // PORTED_RVA: 0x89e5c80
        public event Action<IBuilderComponentModel> SlotChanged;

        // PORTED_RVA: 0x89e5de0
        public event Action<IBuilderComponentModel> SlotStateChanged;

        // PORTED_RVA: 0x89e6738
        public string Id => _id;

        // PORTED_RVA: 0x89e6740
        public IFurnitureDescription Description => _description.Value;

        // PORTED_RVA: 0x89e67e4
        public Int2 Position => _builderPositionField.Value;

        // PORTED_RVA: 0x89e67fc
        public int State => _builderStateField.Value;

        // PORTED_RVA: 0x89e68a0
        public IBuilderFurnitureStateDescription StateDescription => _description.Value.States[State];

        // PORTED_RVA: 0x89e6a44
        public bool IsEmpty => _slot.Value == null;

        // PORTED_RVA: 0x89e6a70
        public IFurnitureDescription Slot => _slot.Value;

        // PORTED_RVA: 0x89e6a8c
        public int SlotState => _slotState.Value;

        // PORTED_RVA: 0x89e5f40
        public BuilderComponentModel(IUpdater<IFurnitureEntity> updater)
        {
            _id = updater.Entity.Id;
            _description = updater.Entity.Furniture;
            _builderPositionField = new Int2Field(updater, updater.Entity.BuilderGridPosition);
            _builderStateField = new IntField(updater, updater.Entity.FurnitureState);
            _slot = new SelectedField<IFurnitureDescription>(updater, updater.Entity.FurnitureSlot);
            _slotState = new IntField(updater, updater.Entity.FurnitureSlotState);
            _removeFlag = new BoolField(updater, updater.Entity.RemoveFlag);
        }

        // PORTED_RVA: 0x89e6698
        private void OnPositionChanged(int oldX, int oldY, int newX, int newY)
        {
            PositionChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x89e66b8
        private void OnStateChanged(string entityId, int oldValue, int newValue)
        {
            StateChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x89e66d8
        private void OnRemoveFlagChanged(string entityid, bool oldvalue, bool newvalue)
        {
            RemoveFlagChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x89e66f8
        private void OnSlotValueChanged(string entityid, IFurnitureDescription oldvalue, IFurnitureDescription newvalue)
        {
            SlotChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x89e6718
        private void OnSlotStateValueChanged(string entityid, int oldvalue, int newvalue)
        {
            SlotStateChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x89e6aa8
        public void AddListener()
        {
            _builderPositionField.AddListener();
            _builderStateField.AddListener();
            _slot.AddListener();
            _removeFlag.AddListener();
            _slotState.AddListener();
            _builderPositionField.ValueChanged += OnPositionChanged;
            _builderStateField.ValueChanged += OnStateChanged;
            _slot.ValueChanged += OnSlotValueChanged;
            _removeFlag.ValueChanged += OnRemoveFlagChanged;
            _slotState.ValueChanged += OnSlotStateValueChanged;
        }

        // PORTED_RVA: 0x89e6e90
        public void RemoveListener()
        {
            _builderPositionField.RemoveListener();
            _builderStateField.RemoveListener();
            _slot.RemoveListener();
            _removeFlag.RemoveListener();
            _slotState.RemoveListener();
            _builderPositionField.ValueChanged -= OnPositionChanged;
            _builderStateField.ValueChanged -= OnStateChanged;
            _slot.ValueChanged -= OnSlotValueChanged;
            _removeFlag.ValueChanged -= OnRemoveFlagChanged;
            _slotState.ValueChanged -= OnSlotStateValueChanged;
        }
    }
}
