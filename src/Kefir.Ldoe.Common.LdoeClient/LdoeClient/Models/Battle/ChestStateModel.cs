// PORTED_CLASS: LdoeClient.Models.Battle.ChestStateModel
using System;

namespace LdoeClient.Models.Battle
{
    public abstract class ChestStateModel : IChestStateModel
    {
        private ChestState _value;

        // PORTED_RVA: 0x8a06830
        public event Action<IChestStateModel, ChestState, ChestState> ValueChanged;

        // PORTED_RVA: 0x8a06990
        public ChestState Value
        {
            get
            {
                return _value;
            }
        }

        public abstract void Init();
        public abstract void Dispose();
        public abstract void AddListeners();
        public abstract void RemoveListeners();

        // PORTED_RVA: 0x8a06998
        protected void SetState(ChestState newState)
        {
            if (_value != newState)
            {
                ChestState oldState = _value;
                _value = newState;
                CallValueChanged(oldState, newState);
            }
        }

        // PORTED_RVA: 0x8a069d0
        private void CallValueChanged(ChestState oldState, ChestState newState)
        {
            if (ValueChanged != null)
            {
                ValueChanged(this, oldState, newState);
            }
        }

        // PORTED_RVA: 0x8a069fc
        protected ChestStateModel()
        {
        }
    }
}
