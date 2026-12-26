// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.LocationObjectExistRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class LocationObjectExistRequirementObserver : RequirementObserver<LocationObjectExistRequirement>
    {
        private LocationModel _contextLocation;

        // PORTED_RVA: 0x47b4e1c
        public LocationObjectExistRequirementObserver(IEntity entity, LocationObjectExistRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b4e7c
        protected override void OnAttach()
        {
            _contextLocation = _entity.Context.Location;
            if (_contextLocation != null)
            {
                _contextLocation.LocationObjects.Added += OnLocationObjectsChanged;
                _contextLocation.LocationObjects.Removed += OnLocationObjectsChanged;
            }
        }

        // PORTED_RVA: 0x47b5028
        private void OnLocationObjectsChanged(IndexedCollection<LocationObjectModel, EntityContext> collection, LocationObjectModel item)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x47b502c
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

        // PORTED_RVA: 0x47b50c0
        protected override void OnDetach()
        {
            if (_contextLocation != null)
            {
                _contextLocation.LocationObjects.Added -= OnLocationObjectsChanged;
                _contextLocation.LocationObjects.Removed -= OnLocationObjectsChanged;
            }
        }
    }
}
