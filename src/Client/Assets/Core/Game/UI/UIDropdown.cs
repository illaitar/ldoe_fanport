// PORTED_CLASS: Assets.Core.Game.UI.UIDropdown
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.UI
{
    public class UIDropdown : TMP_Dropdown
    {
        // PORTED_RVA: 0x47fe400
        // PORTED_RVA: 0x47fe49c
        public event EventHandler OnDropdownShown;

        // PORTED_RVA: 0x47fe538
        protected override GameObject CreateDropdownList(GameObject template)
        {
            GameObject dropdownList = base.CreateDropdownList(template);
            OnDropdownShown?.Invoke(this, EventArgs.Empty);
            return dropdownList;
        }

        // PORTED_RVA: 0x47fe5d4
        public UIDropdown()
        {
        }
    }
}
