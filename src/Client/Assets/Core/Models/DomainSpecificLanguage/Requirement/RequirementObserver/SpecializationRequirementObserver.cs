// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.SpecializationRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class SpecializationRequirementObserver : RequirementObserver<SpecializationRequirement>
    {
        private LocationModel _contextLocation;

        // PORTED_RVA: 0x47c1bd0
        public SpecializationRequirementObserver(IEntity entity, SpecializationRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c1c30
        protected override void OnAttach()
        {
            _contextLocation = _entity.Context.Location;
            if (_contextLocation != null && _contextLocation.RoomsModel != null)
            {
                _contextLocation.RoomsModel.Changed += OnRoomsModelChanged;
            }
        }

        // PORTED_RVA: 0x47c1dc0
        private void OnRoomsModelChanged()
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47c1dc4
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

        // PORTED_RVA: 0x47c1e58
        protected override void OnDetach()
        {
            if (_contextLocation != null && _contextLocation.RoomsModel != null)
            {
                _contextLocation.RoomsModel.Changed -= OnRoomsModelChanged;
            }
        }
    }
}
