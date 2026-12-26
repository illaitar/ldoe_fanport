// PORTED_CLASS: Assets.Core.Game.UI.State.TaskPanelLogicsStateObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public class TaskPanelLogicsStateObserver : StateGameObjectObserver
    {
        [SerializeField]
        private StateGameObject _containerToDisable;

        private const int _disabledState = 0;
        private const int _enabledState = 1;

        // PORTED_RVA: 0x48061b8
        protected override void OnInit()
        {
            base.OnInit();
            AdjustContainerEnabled();
        }

        // PORTED_RVA: 0x4806268
        protected override void OnObservableStateChanged(int newState)
        {
            AdjustContainerEnabled();
        }

        // PORTED_RVA: 0x48061d0
        private void AdjustContainerEnabled()
        {
            int stateSum = 0;
            for (int i = 0; i < _observables.Length; i++)
            {
                stateSum += _observables[i].State;
            }

            _containerToDisable.State = stateSum != 0 ? _enabledState : _disabledState;
        }

        // PORTED_RVA: 0x480626c
        public TaskPanelLogicsStateObserver()
        {
        }
    }
}
