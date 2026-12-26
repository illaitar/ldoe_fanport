// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.VisualStatesCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class VisualStatesCharacterExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription>
    {
        private global::Assets.Core.Models.Resources.LimitedResource _health;
        private global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.IVisualStatesCharacterExtensionContainer _container;

        // PORTED_RVA: 0x4bd5970
        public VisualStatesCharacterExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.ExtensionControllerDescription description)
            : base(manager, battleController, controller, description)
        {
            _container = _controller.GetComponent<global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.IVisualStatesCharacterExtensionContainer>();
        }

        // PORTED_RVA: 0x4bd5a20
        protected override void OnActivate()
        {
            _health = _controller.Model.Stats.Get<global::Assets.Core.Models.Resources.LimitedResource>("health");
            _health.AmountChanged += HealthOnChanged;
            UpdateState();
        }

        // PORTED_RVA: 0x4bd5ca4
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bd5ca8
        private void HealthOnChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x4bd5ba0
        private void UpdateState()
        {
            _container.SetVisual((int)(_health.GetAmount() / _health.Maximum * 100.0));
        }

        // PORTED_RVA: 0x4bd5cac
        protected override void OnDeactivate()
        {
            if (_health != null)
            {
                _health.AmountChanged -= HealthOnChanged;
            }

            _health = null;
        }
    }
}
