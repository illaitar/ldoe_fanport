// PORTED_CLASS: Assets.Core.Game.Dialogs.Lift.Controller.LiftDialogSlotController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Lift.Containers;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.Lift.Controller
{
    public class LiftDialogSlotController : ControllerBase
    {
        public LiftDialogSlotContainer Container;
        private GameManager _manager;
        private Selection<LiftDialogSlotController> _selection;
        private LiftDialogContainer _parentContainer;

        // PORTED_RVA: 0x4fcb80c
        public void Init(GameManager manager, Selection<LiftDialogSlotController> selection, LiftDialogContainer parentContainer, string levelText)
        {
            _manager = manager;
            _selection = selection;
            _parentContainer = parentContainer;
            Container.Button.onClick.AddListener(OnClick);
            Container.Number.text = levelText;
        }

        // PORTED_RVA: 0x4fcb914
        public void SetEnable(LiftStates state)
        {
            switch (state)
            {
                case LiftStates.Normal:
                    Container.Image.SetPreparedColor(_parentContainer.AvailableSlot);
                    Container.Number.SetAlpha(1f);
                    break;
                case LiftStates.Inactive:
                    Container.Image.SetPreparedColor(_parentContainer.LockedSlot);
                    Container.Number.SetAlpha(0.3f);
                    break;
                case LiftStates.Active:
                    Container.Image.SetPreparedColor(_parentContainer.CurrentSlot);
                    Container.Number.SetAlpha(1f);
                    break;
            }
        }

        // PORTED_RVA: 0x4fcc690
        private void OnClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_key_beep");
            _selection.Item = this;
        }

        // PORTED_RVA: 0x4fcc714
        public override void Dispose()
        {
            Container.Button.onClick.RemoveListener(OnClick);
            _selection = null;
        }

        // PORTED_RVA: 0x4fcc7bc
        public LiftDialogSlotController()
        {
        }
    }
}
