// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.EffectRequirementObserver
using Assets.Core.Models.Effects;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class EffectRequirementObserver : RequirementObserver<EffectRequirement>
    {
        private IEffects _effects;

        // PORTED_RVA: 0x478d120
        public EffectRequirementObserver(IEntity entity, EffectRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478d180
        protected override void OnAttach()
        {
            _effects = _entity.Get<IEffects>("effects");
            _effects.Changed += OnEffectsChanged;
        }

        // PORTED_RVA: 0x478d334
        protected override void OnDetach()
        {
            _effects.Changed -= OnEffectsChanged;
        }

        // PORTED_RVA: 0x478d428
        private void OnEffectsChanged(IEffects effects)
        {
            UpdateCompletedState();
        }
    }
}
