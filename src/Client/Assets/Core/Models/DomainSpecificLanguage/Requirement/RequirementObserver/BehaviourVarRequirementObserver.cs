// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.BehaviourVarRequirementObserver
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class BehaviourVarRequirementObserver : RequirementObserver<BehaviourVarRequirement>
    {
        private readonly CharacterModel _characterModel;

        // PORTED_RVA: 0x4785b60
        public BehaviourVarRequirementObserver(IEntity entity, BehaviourVarRequirement requirement) : base(entity, requirement)
        {
            _characterModel = (CharacterModel)entity;
        }

        // PORTED_RVA: 0x4785c10
        protected override void OnAttach()
        {
            _characterModel.BehaviourVarChanged += OnBehaviourVarChanged;
        }

        // PORTED_RVA: 0x4785ca0
        protected override void OnDetach()
        {
            _characterModel.BehaviourVarChanged -= OnBehaviourVarChanged;
        }

        // PORTED_RVA: 0x4785d30
        private void OnBehaviourVarChanged()
        {
            UpdateCompletedState();
        }
    }
}
