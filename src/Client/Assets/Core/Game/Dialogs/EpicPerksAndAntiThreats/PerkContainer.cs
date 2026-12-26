// PORTED_CLASS: Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.PerkContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats
{
    public class PerkContainer : MonoBehaviour
    {
        public GameObject Root;
        public Image Image;
        public CustomText Title;
        public CustomText Description;
        public Button Button;
        [Space]
        public StateImage TypeItemState;
        public int TypePerkState;
        public int TypedAntiThreat;
        [Space]
        public StateGroup ItemState;
        public int NewItemState;
        public int DefaultItemState;
        public int SelectedItemState;
        public int AppliedItemState;

        // PORTED_RVA: 0x51edf9c
        public PerkContainer()
        {
        }
    }
}
