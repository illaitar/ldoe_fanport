// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatsSortOption
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatsSortOption : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
    {
        [SerializeField]
        private CatsListSortDropdownController _dropdownController;
        [SerializeField]
        private StateGroup _sortDirectionState;

        // PORTED_RVA: 0x5288ca8
        // PORTED_RVA: 0x5288e94
        // PORTED_RVA: 0x52894e0
        // PORTED_RVA: 0x52895d8
        // PORTED_RVA: 0x5289640
        // PORTED_RVA: 0x5289648
        public event Action<CatsSortOption> Clicked = delegate { };

        // PORTED_RVA: 0x5289484
        public StateGroup SortDirectionState => _sortDirectionState;

        // PORTED_RVA: 0x528948c
        private void OnEnable()
        {
            _dropdownController.AddOption(this);
        }

        // PORTED_RVA: 0x52894a4
        private void OnDisable()
        {
            _dropdownController.RemoveOption(this);
        }

        // PORTED_RVA: 0x52894bc
        void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
        {
            Clicked(this);
        }

        // PORTED_RVA: 0x52894e0
        public CatsSortOption()
        {
        }
    }
}
