// PORTED_CLASS: Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.PerksListingContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats
{
    public class PerksListingContainer : MonoBehaviour
    {
        public List<PerkController> Perks;
        [Space]
        public TMP_Dropdown Dropdown;
        public string PerksAndAntiThreatsDropdownTerm;
        public int PerksAndAntiThreatsDropdownValue;
        public string PerksDropdownTerm;
        public int PerksDropdownValue;
        public string AntiThreatsDropdownTerm;
        public int AntiThreatsDropdownValue;
        [Space]
        public StateGroup PerkListingState;
        public int HaveNotAnyPerksState;
        public int HavePerksState;
        public Button ApplyButton;

        // PORTED_RVA: 0x51eeb7c
        public PerksListingContainer()
        {
        }
    }
}
