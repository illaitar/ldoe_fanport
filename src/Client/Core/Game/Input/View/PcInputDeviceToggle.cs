using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Core.Game.Input.View
{
    public class PcInputDeviceToggle : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
    {
        [SerializeField]
        private List<ToggleState> _toggleStates;
        private Dictionary<int, string> _toggleStatesDictionary;
        private bool _isActive;

        public event Action<string> ControlSchemeChangeRequested;

        public void Init()
        {
            _toggleStatesDictionary = new Dictionary<int, string>();
            foreach (ToggleState state in _toggleStates)
            {
                _toggleStatesDictionary[state.State] = state.ControlSchemeName;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            CallChanged();
        }

        private void CallChanged()
        {
            _isActive = !_isActive;
            ControlSchemeChangeRequested?.Invoke(_toggleStatesDictionary[_isActive ? 1 : 0]);
        }

        public PcInputDeviceToggle()
        {
        }
    }
}
