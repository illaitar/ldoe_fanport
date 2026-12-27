// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.PetsSortOption
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Pets
{
    public class PetsSortOption : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
    {
        [SerializeField]
        private PetsSortDropdownController _dropdownController;

        [SerializeField]
        private StateGroup _sortDirectionState;

        // PORTED_RVA: 0x4ee9d4c, 0x4ee9eb0
        public event Action<PetsSortOption> Clicked;

        // PORTED_RVA: 0x4eea3a8
        public StateGroup SortDirectionState => _sortDirectionState;

        // PORTED_RVA: 0x4eea3b0
        private void OnEnable()
        {
            _dropdownController.AddOption(this);
        }

        // PORTED_RVA: 0x4eea3c8
        private void OnDisable()
        {
            _dropdownController.RemoveOption(this);
        }

        // PORTED_RVA: 0x4eea3e0
        void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
        {
            Clicked(this);
        }

        // PORTED_RVA: 0x4eea404
        public PetsSortOption()
        {
            Clicked = delegate { };
        }
    }
}
