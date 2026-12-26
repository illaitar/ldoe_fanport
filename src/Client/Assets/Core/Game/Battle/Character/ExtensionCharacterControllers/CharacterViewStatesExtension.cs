// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterViewStatesExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class CharacterViewStatesExtension : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.CharacterExtensionBase<global::Assets.Core.Models.Avatar.View.CharacterViewStatesDescription>
    {
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.IAmountObserver _observer;
        private readonly global::Assets.Core.Game.UI.State.StateElementBase _container;

        // PORTED_RVA: 0x4bcee60
        public CharacterViewStatesExtension(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.Avatar.View.CharacterViewStatesDescription description)
            : base(manager, battleController, controller, description)
        {
            _observer = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.IAmountObserver>(
                _description.CurrentStateNumber.Type,
                _controller.Model,
                _description.CurrentStateNumber);
            _container = controller.CharacterContainer.CharacterViewStates;
        }

        // PORTED_RVA: 0x4bcf0a0
        protected override void OnActivate()
        {
            UpdateState(false);
            _observer.Attach();
            _observer.Changed += OnAmountChanged;
        }

        // PORTED_RVA: 0x4bcf264
        protected override void OnDeactivate()
        {
            _observer.Changed -= OnAmountChanged;
            _observer.Detach();
        }

        // PORTED_RVA: 0x4bcf3bc
        protected int GetCurrentStateNumber()
        {
            return (int)_description.CurrentStateNumber.Generate(_controller.Model, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4bcf4b4
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4bcf4b8
        private void OnAmountChanged(global::Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.IAmountObserver observer)
        {
            UpdateState(false);
        }

        // PORTED_RVA: 0x4bcf200
        private void UpdateState(bool immediate)
        {
            int state = GetCurrentStateNumber();
            if (_container.State != state)
            {
                _container.State = state;
            }
        }
    }
}
