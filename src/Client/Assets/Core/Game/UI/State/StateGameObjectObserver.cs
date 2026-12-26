// PORTED_CLASS: Assets.Core.Game.UI.State.StateGameObjectObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public abstract class StateGameObjectObserver : MonoBehaviour
    {
        [SerializeField]
        protected StateGameObject[] _observables;

        // PORTED_RVA: 0x47fff7c
        public void Init()
        {
            OnInit();
        }

        // PORTED_RVA: 0x47fff88
        public void Dispose()
        {
            OnDispose();
        }

        // PORTED_RVA: 0x47fff94
        protected virtual void OnInit()
        {
            for (int i = 0; i < _observables.Length; i++)
            {
                _observables[i].StateChanged += OnObservableStateChanged;
            }
        }

        // PORTED_RVA: 0x4800050
        protected virtual void OnDispose()
        {
            for (int i = 0; i < _observables.Length; i++)
            {
                _observables[i].StateChanged -= OnObservableStateChanged;
            }
        }

        protected abstract void OnObservableStateChanged(int newState);

        // PORTED_RVA: 0x480010c
        protected StateGameObjectObserver()
        {
        }
    }
}
