// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.TriggerLocationRequirementObserver
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class TriggerLocationRequirementObserver : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RequirementObserver<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TriggerLocationRequirement>
    {
        private global::Assets.Core.Models.Users.LocationModel _location;

        // PORTED_RVA: 0x47c5d1c
        public TriggerLocationRequirementObserver(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TriggerLocationRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c5d7c
        protected override void OnAttach()
        {
            _location = _entity as global::Assets.Core.Models.Users.LocationModel ?? _entity.Context.Location;
            if (_location != null)
            {
                _location.TriggerChanged += InverseLocationTriggerChanged;
            }
        }

        // PORTED_RVA: 0x47c5ecc
        private void InverseLocationTriggerChanged(string triggerid, bool value)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47c5ed0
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

        // PORTED_RVA: 0x47c5f64
        protected override void OnDetach()
        {
            if (_location != null)
            {
                _location.TriggerChanged -= InverseLocationTriggerChanged;
            }
        }
    }
}
