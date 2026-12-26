// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.QuickButtonController
using Assets.Core.Game.Battle.Gui.MainUI.Dpad;
using Assets.Core.Models.State;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class QuickButtonController : UiSwithButtonController
    {
        [SerializeField]
        private string _keyId;
        private IState _manualMoveState;
        protected QuickButtonDpadController _dpadController;
        private QuickButtonContainer _container;

        // PORTED_RVA: 0x4d0844c
        public override string KeyId => _keyId;

        // PORTED_RVA: 0x4d08454
        public override string InputActionId => "Battle/QuickSlot1";

        // PORTED_RVA: 0x4d08494
        protected override void OnInit()
        {
            AttachToCharacterMove();
            _container = (QuickButtonContainer)Container;
            _container.Init(Manager.EntityContext);
            _dpadController = _container.DpadController;
            _dpadController.Init(Manager, new QuickButtonDpadProducer(Manager, "quick"));
        }

        // PORTED_RVA: 0x4d08604
        protected void AttachToCharacterMove()
        {
            _manualMoveState = Manager.Player.Character.States["manual_move"];
            _manualMoveState.Changed += OnManualMoveStateChanged;
        }

        // PORTED_RVA: 0x4d087b8
        private void OnManualMoveStateChanged(IState state)
        {
            if (state.Activated)
            {
                CancelPress();
            }
        }

        // PORTED_RVA: 0x4d088b4
        protected override void OnDispose()
        {
            _manualMoveState.Changed -= OnManualMoveStateChanged;
            _dpadController.Dispose();
        }

        // PORTED_RVA: 0x4d089bc
        public QuickButtonController()
        {
        }
    }
}
