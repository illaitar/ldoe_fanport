// PORTED_CLASS: Models.Model.StealthState.StealthState
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Models.Model.StealthState
{
    public class StealthState : Model<BoolProperty>, IStealthState, IModel, IProperty, IIdentified
    {
        private bool _markedEnter;
        private bool _markedLeave;

        // PORTED_RVA: 0x8b3d2c4
        // PORTED_RVA: 0x8b3d360
        public event StealthStateHandler StateChanged;

        // PORTED_RVA: 0x8b3d3fc
        public StealthState(string id, IEntity entity)
            : base(entity, new BoolProperty(id, false))
        {
            _data.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x8b3d510
        private void OnUpdated(bool oldValue, bool newValue)
        {
            CallStateChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b3d570
        public bool IsMarkedEnter()
        {
            return _markedEnter;
        }

        // PORTED_RVA: 0x8b3d578
        public bool IsMarkedLeave()
        {
            return _markedLeave;
        }

        // PORTED_RVA: 0x8b3d580
        public void MarkEnter()
        {
            _markedEnter = true;
        }

        // PORTED_RVA: 0x8b3d58c
        public void MarkLeave()
        {
            _markedLeave = true;
        }

        // PORTED_RVA: 0x8b3d598
        public void ClearMarks()
        {
            _markedEnter = false;
            _markedLeave = false;
        }

        // PORTED_RVA: 0x8b3d5a0
        public bool IsInStealth()
        {
            return _data.Value;
        }

        // PORTED_RVA: 0x8b3d5e8
        public void Enter()
        {
            bool oldValue = IsInStealth();
            _data.Value = true;
            CallStateChanged(oldValue, true);
        }

        // PORTED_RVA: 0x8b3d67c
        public void Leave()
        {
            bool oldValue = IsInStealth();
            _data.Value = false;
            CallStateChanged(oldValue, false);
        }

        // PORTED_RVA: 0x8b3d540
        private void CallStateChanged(bool oldValue, bool newValue)
        {
            StateChanged?.Invoke(this, oldValue, newValue);
        }
    }
}
