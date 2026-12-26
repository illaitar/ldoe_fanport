// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponTableMenuCardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class WeaponTableMenuCardController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        [SerializeField]
        private WeaponTableMenuCardContainer _container;

        private GameManager _manager;
        private Selection<WeaponTableMenuCardController> _selection;
        private bool _isActive;

        // PORTED_RVA: 0x4db809c
        public string UiId => _container.UiId;

        // PORTED_RVA: 0x4db831c
        public void Init(GameManager manager, Selection<WeaponTableMenuCardController> selection, bool isActive)
        {
            _manager = manager;
            _selection = selection;
            _isActive = isActive;
            _container.StateGroup.State = isActive ? 0 : 1;
            _container.Button.interactable = _isActive;
        }

        // PORTED_RVA: 0x4db90cc
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4db90d0
        public void OnPointerClick(PointerEventData eventData)
        {
            if (_isActive)
            {
                _manager.SoundManager.PlaySound("sounds/interface/main_click");
                _selection.Item = this;
            }
        }

        // PORTED_RVA: 0x4db9138
        public WeaponTableMenuCardController()
        {
        }
    }
}
