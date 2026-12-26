// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.TickRequirementObserver
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class TickRequirementObserver : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RequirementObserver<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>
    {
        // PORTED_RVA: 0x47c47d0
        public TickRequirementObserver(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c4830
        protected override void OnAttach()
        {
            _entity.Context.ModelView.SecondsRate.OnTick += OnTick;
        }

        // PORTED_RVA: 0x47c4938
        private void OnTick()
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47c493c
        private void CheckRequirement()
        {
            if (Check())
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x47c49d0
        protected override void OnDetach()
        {
            _entity.Context.ModelView.SecondsRate.OnTick -= OnTick;
        }
    }
}
