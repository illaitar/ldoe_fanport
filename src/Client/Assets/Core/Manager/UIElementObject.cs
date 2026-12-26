using System;
using UnityEngine;

namespace Assets.Core.Manager
{
    public class UIElementObject : MonoBehaviour
    {
        [SerializeField]
        private string _id;
        [SerializeField]
        private bool _disableMask;

        public event Action<UIElementObject, UIElementState> OnStateUpdate;

        public string Id => _id;
        public bool DisableMask => _disableMask;
        public UIElementState CurrentState { get; private set; }

        private void Awake()
        {
            Register();
        }

        public void ChangeUIId(string newId)
        {
            UnRegister();
            _id = newId;
            Register();
        }

        private void Register()
        {
            UIElementsStorage.Register(this);
        }

        private void UnRegister()
        {
            UIElementsStorage.UnRegister(this);
        }

        private void OnDestroy()
        {
            UnRegister();
        }

        private void OnEnable()
        {
            CurrentState = UIElementState.Active;
            OnStateUpdate?.Invoke(this, UIElementState.Active);
        }

        private void OnDisable()
        {
            CurrentState = UIElementState.Disable;
            OnStateUpdate?.Invoke(this, UIElementState.Disable);
        }

        public UIElementObject()
        {
        }
    }
}
