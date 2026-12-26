// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.Containers.ModeSlotContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable.Containers
{
    public class ModeSlotContainer : MonoBehaviour
    {
        public GameObject Root;
        public Image Icon;
        public Image Selection;
        public GameObject Notify;
        public CustomText Description;
        public StateGroup StateGroup;

        [SerializeField]
        private UIElementObject _uiElementObject;

        // PORTED_RVA: 0x4dc72cc
        public string UiId => _uiElementObject.Id;

        // PORTED_RVA: 0x4dc72e4
        public void ChangeUiId(string id)
        {
            _uiElementObject.ChangeUIId(id);
        }

        // PORTED_RVA: 0x4dc72fc
        public ModeSlotContainer()
        {
        }
    }
}
