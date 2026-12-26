// PORTED_CLASS: UnityEngine.UI.ExtensionsToggleGroup
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
    [AddComponentMenu("UI/Extensions/Extensions Toggle Group")]
    [DisallowMultipleComponent]
    public class ExtensionsToggleGroup : UIBehaviour
    {
        [Serializable]
        public class ToggleGroupEvent : UnityEvent<bool>
        {
            // PORTED_RVA: 0x9551c30
            public ToggleGroupEvent()
            {
            }
        }

        [SerializeField]
        private bool m_AllowSwitchOff;
        private List<ExtensionsToggle> m_Toggles = new List<ExtensionsToggle>();
        public ToggleGroupEvent onToggleGroupChanged = new ToggleGroupEvent();
        public ToggleGroupEvent onToggleGroupToggleChanged = new ToggleGroupEvent();

        // PORTED_RVA: 0x9551b34
        // PORTED_RVA: 0x9551b3c
        public bool allowSwitchOff
        {
            get
            {
                return m_AllowSwitchOff;
            }
            set
            {
                m_AllowSwitchOff = value;
            }
        }

        // PORTED_RVA: 0x9551b44
        // PORTED_RVA: 0x9551b4c
        public ExtensionsToggle SelectedToggle { get; private set; }

        // PORTED_RVA: 0x9551b54
        protected ExtensionsToggleGroup()
        {
        }

        // PORTED_RVA: 0x9551c78
        private void ValidateToggleIsInGroup(ExtensionsToggle toggle)
        {
            if (toggle == null || !m_Toggles.Contains(toggle))
            {
                throw new ArgumentException(string.Format("Toggle {0} is not part of ToggleGroup {1}", toggle, this));
            }
        }

        // PORTED_RVA: 0x95516e0
        public void NotifyToggleOn(ExtensionsToggle toggle)
        {
            ValidateToggleIsInGroup(toggle);
            for (int i = 0; i < m_Toggles.Count; i++)
            {
                if (m_Toggles[i] == toggle)
                {
                    SelectedToggle = toggle;
                }
                else
                {
                    m_Toggles[i].isOn = false;
                }
            }
            onToggleGroupChanged.Invoke(AnyTogglesOn());
        }

        // PORTED_RVA: 0x9551488
        public void UnregisterToggle(ExtensionsToggle toggle)
        {
            if (m_Toggles.Contains(toggle))
            {
                m_Toggles.Remove(toggle);
                toggle.onValueChanged.RemoveListener(NotifyToggleChanged);
            }
        }

        // PORTED_RVA: 0x9551dc0
        private void NotifyToggleChanged(bool isOn)
        {
            onToggleGroupToggleChanged.Invoke(isOn);
        }

        // PORTED_RVA: 0x955158c
        public void RegisterToggle(ExtensionsToggle toggle)
        {
            if (!m_Toggles.Contains(toggle))
            {
                m_Toggles.Add(toggle);
                toggle.onValueChanged.AddListener(NotifyToggleChanged);
            }
        }

        // PORTED_RVA: 0x9551970
        // PORTED_RVA: 0x955215c
        // PORTED_RVA: 0x95521c4
        // PORTED_RVA: 0x95521cc
        public bool AnyTogglesOn()
        {
            return m_Toggles.Find(x => x.isOn) != null;
        }

        // PORTED_RVA: 0x9551e18
        // PORTED_RVA: 0x95521e0
        public IEnumerable<ExtensionsToggle> ActiveToggles()
        {
            return m_Toggles.Where(x => x.isOn);
        }

        // PORTED_RVA: 0x9551f14
        public void SetAllTogglesOff()
        {
            bool oldAllowSwitchOff = m_AllowSwitchOff;
            m_AllowSwitchOff = true;
            for (int i = 0; i < m_Toggles.Count; i++)
            {
                m_Toggles[i].isOn = false;
            }
            m_AllowSwitchOff = oldAllowSwitchOff;
        }

        // PORTED_RVA: 0x9551fbc
        public void HasTheGroupToggle(bool value)
        {
            Debug.Log("Testing, the group has toggled [" + value.ToString() + "]");
        }

        // PORTED_RVA: 0x955208c
        public void HasAToggleFlipped(bool value)
        {
            Debug.Log("Testing, a toggle has toggled [" + value.ToString() + "]");
        }
    }
}
