// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.DpadAxesEventSource
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public class DpadAxesEventSource
    {
        private bool _axesStateActivatedLast;
        private bool _axesLocalState;

        // PORTED_RVA: 0x4a82a60
        // PORTED_RVA: 0x4a82afc
        public event global::System.Action OnAxesStartMoving;

        // PORTED_RVA: 0x4a82b98
        // PORTED_RVA: 0x4a82ba0
        public global::UnityEngine.Vector2 AxesState { get; private set; }

        // PORTED_RVA: 0x4a82ba8
        public bool AxesActivated => AxesState != global::UnityEngine.Vector2.zero;

        // PORTED_RVA: 0x4a82c10
        public void SetAxesState(global::UnityEngine.Vector2 axesState)
        {
            AxesState = axesState;
            _axesLocalState = AxesActivated;
            if (_axesLocalState && _axesLocalState != _axesStateActivatedLast)
            {
                CallAxesStartMoving();
            }

            _axesStateActivatedLast = _axesLocalState;
        }

        // PORTED_RVA: 0x4a82c70
        private void CallAxesStartMoving()
        {
            OnAxesStartMoving?.Invoke();
        }

        // PORTED_RVA: 0x4a82c8c
        public DpadAxesEventSource()
        {
        }
    }
}
