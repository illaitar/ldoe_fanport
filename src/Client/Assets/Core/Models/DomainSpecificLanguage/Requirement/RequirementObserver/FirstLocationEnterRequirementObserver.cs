// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.FirstLocationEnterRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class FirstLocationEnterRequirementObserver : RequirementObserver<FirstLocationEnterRequirement>
    {
        private GlobalMapMovement _globalMapMovement;

        // PORTED_RVA: 0x478fd20
        public FirstLocationEnterRequirementObserver(IEntity entity, FirstLocationEnterRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478fd80
        protected override void OnAttach()
        {
            _globalMapMovement = _entity.Get<GlobalMapMovement>("global_map");
            if (_globalMapMovement != null)
            {
                _globalMapMovement.Changed += OnChanged;
                _globalMapMovement.EnteredLocation += OnChanged;
                _globalMapMovement.LeftLocation += OnChanged;
            }
        }

        // PORTED_RVA: 0x478ff44
        private void OnChanged()
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x478ff48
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

        // PORTED_RVA: 0x478ffdc
        protected override void OnDetach()
        {
            if (_globalMapMovement != null)
            {
                _globalMapMovement.Changed -= OnChanged;
                _globalMapMovement.EnteredLocation -= OnChanged;
                _globalMapMovement.LeftLocation -= OnChanged;
            }
        }
    }
}
