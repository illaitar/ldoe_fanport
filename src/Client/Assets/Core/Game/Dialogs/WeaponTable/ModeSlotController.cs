// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.ModeSlotController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.WeaponTable.Containers;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class ModeSlotController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        [SerializeField]
        private ModeSlotContainer _container;

        private GameManager _manager;
        private Selection<ModeSlotController> _selection;

        public string SlotId { get; private set; }

        // PORTED_RVA: 0x4db0208
        public ModeSlotContainer Container => _container;

        // PORTED_RVA: 0x4db0210
        public void Init(GameManager manager, Selection<ModeSlotController> selection, string slotId, string modIcon = null)
        {
            _manager = manager;
            _selection = selection;
            SlotId = slotId;
            _container.ChangeUiId("customize_weapon_mode_slot_" + SlotId);
            if (string.IsNullOrEmpty(modIcon))
            {
                modIcon = _manager.References.WeaponSlotsView[SlotId].Icon;
            }

            _container.Icon.sprite = _manager.LoadManager.GetSprite(modIcon);
            _container.Notify.SetActive(false);
            _container.Root.SetSafeActive(true);
            Attach();
        }

        // PORTED_RVA: 0x4db039c
        private void Attach()
        {
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x4db0440
        public void OnPointerClick(PointerEventData eventData)
        {
            _selection.Item = this;
        }

        // PORTED_RVA: 0x4db0494
        public void SetSlotAvailability(bool availability)
        {
            _container.Notify.SetActive(availability);
        }

        // PORTED_RVA: 0x4db04bc
        public override void Dispose()
        {
            Detach();
            if (_container.Root.activeSelf)
            {
                _container.Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4db04e8
        private void Detach()
        {
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
            }
        }

        // PORTED_RVA: 0x4db0598
        private void OnSelected(Selection<ModeSlotController> self, ModeSlotController olditem, ModeSlotController newitem)
        {
            _container.Selection.enabled = newitem == this;
        }

        // PORTED_RVA: 0x4db061c
        public ModeSlotController()
        {
        }
    }
}
