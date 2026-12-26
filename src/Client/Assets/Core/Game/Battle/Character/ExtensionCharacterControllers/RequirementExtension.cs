// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.RequirementExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public abstract class RequirementExtension : CharacterExtensionBase<RequirementExtensionDescription>
    {
        protected readonly IRequirementObserver _observer;

        // PORTED_RVA: 0x4bcdeec
        protected RequirementExtension(GameManager manager, BattleController battleController, CharacterController controller, RequirementExtensionDescription description)
            : base(manager, battleController, controller, description)
        {
            _observer = FactoryManager.Factory.Build<IRequirementObserver>(_description.Requirement.Type, _controller.Model, _description.Requirement);
        }

        // PORTED_RVA: 0x4bd4b30
        protected override void OnActivate()
        {
            UpdateState(true);
            _observer.Attach();
            _observer.Changed += OnRequirementChanged;
        }

        // PORTED_RVA: 0x4bd47a8
        protected override void OnDeactivate()
        {
            _observer.Changed -= OnRequirementChanged;
            _observer.Detach();
        }

        // PORTED_RVA: 0x4bd4c9c
        private void OnRequirementChanged(IRequirementObserver observer)
        {
            UpdateState(false);
        }

        // PORTED_RVA: 0x4bd4cac
        protected override void OnUpdate(double deltaTime)
        {
        }

        protected abstract void UpdateState(bool immediate);
    }
}
