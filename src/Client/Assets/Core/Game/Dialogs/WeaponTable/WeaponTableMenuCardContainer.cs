// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponTableMenuCardContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class WeaponTableMenuCardContainer : MonoBehaviour
    {
        public StateGroup StateGroup;
        public Button Button;

        [SerializeField]
        private UIElementObject _uiElementObject;

        // PORTED_RVA: 0x4db90ac
        public string UiId => _uiElementObject.Id;

        // PORTED_RVA: 0x4db90c4
        public WeaponTableMenuCardContainer()
        {
        }
    }
}
