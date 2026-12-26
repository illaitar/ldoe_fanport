// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.HiddenCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class HiddenCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.HiddenCharacterExtensionControllerDescription>
    {
        private global::Assets.Core.Models.State.IState _hiddenState;
        private global::Assets.Core.Models.State.IState _hiddenIconState;

        // PORTED_RVA: 0x4bd1a68
        public HiddenCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.HiddenCharacterExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
        }

        // PORTED_RVA: 0x4bd1ae0
        protected override void OnActivate()
        {
            _hiddenState = _controller.Model.States["hidden"];
            _hiddenState.Changed += HiddenStateOnChanged;
            SetVisible(!_hiddenState.Activated);
        }

        // PORTED_RVA: 0x4bd1fb4
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bd1fb8
        private void HiddenStateOnChanged(global::Assets.Core.Models.State.IState state)
        {
            SetVisible(!state.Activated);
        }

        // PORTED_RVA: 0x4bd1cfc
        private void SetVisible(bool state)
        {
            if (!_controller.IsDead)
            {
                global::UnityEngine.GameObject icon = _controller.CharacterContainer.MiniMapIconCustom != null
                    ? _controller.CharacterContainer.MiniMapIconCustom
                    : _controller.CharacterContainer.MiniMapIconLive;
                icon.SetSafeActive(state);
                if (_description.MoveControlRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
                {
                    _controller.CharacterContainer.SetCharacterMoveActive(state);
                }
            }

            foreach (global::UnityEngine.Renderer renderer in _controller.CharacterContainer.Renderers)
            {
                renderer.enabled = state;
            }
        }

        // PORTED_RVA: 0x4bd206c
        protected override void OnDeactivate()
        {
            _hiddenState.Changed -= HiddenStateOnChanged;
        }
    }
}
