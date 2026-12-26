// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.HiddenIconCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.State;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class HiddenIconCharacterExtension : CharacterExtensionBase<HiddenIconCharacterExtensionControllerDescription>
    {
        private IState _hiddenState;
        private IState _hiddenIconState;

        // PORTED_RVA: 0x4bd2160
        public HiddenIconCharacterExtension(GameManager manager, BattleController battleController, CharacterController controller, HiddenIconCharacterExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
        }

        // PORTED_RVA: 0x4bd21d8
        protected override void OnActivate()
        {
            _hiddenState = _controller.Model.States["hidden"];
            _hiddenState.Changed += HiddenStateOnChanged;
            _hiddenIconState = _controller.Model.States["hidden_icon"];
            _hiddenIconState.Changed += HiddenIconStateOnChanged;
            UpdateHidden(!_hiddenIconState.Activated);
        }

        // PORTED_RVA: 0x4bd2768
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bd276c
        private void HiddenStateOnChanged(IState state)
        {
            UpdateHidden(!_hiddenIconState.Activated);
        }

        // PORTED_RVA: 0x4bd2820
        private void HiddenIconStateOnChanged(IState state)
        {
            UpdateHidden(!state.Activated);
        }

        // PORTED_RVA: 0x4bd2534
        private void UpdateHidden(bool state)
        {
            if (_controller.IsDead || _hiddenState.Activated)
            {
                return;
            }
            if (_controller.CharacterContainer.MiniMapIconCustom != null)
            {
                _controller.CharacterContainer.MiniMapIconCustom.SetSafeActive(state);
            }
            else
            {
                _controller.CharacterContainer.MiniMapIconLive.SetSafeActive(state);
            }
            if (_description.MoveControlRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                _controller.CharacterContainer.SetCharacterMoveActive(state);
            }
        }

        // PORTED_RVA: 0x4bd28d4
        protected override void OnDeactivate()
        {
            _hiddenState.Changed -= HiddenStateOnChanged;
            _hiddenIconState.Changed -= HiddenIconStateOnChanged;
        }
    }
}
