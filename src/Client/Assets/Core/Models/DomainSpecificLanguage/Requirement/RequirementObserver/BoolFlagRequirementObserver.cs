// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.BoolFlagRequirementObserver
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class BoolFlagRequirementObserver : RequirementObserver<BoolFlagRequirement>
    {
        private BoolFlag _flag;

        // PORTED_RVA: 0x478729c
        public BoolFlagRequirementObserver(IEntity entity, BoolFlagRequirement requirement) : base(entity, requirement)
        {
            _flag = entity.Context.Player.BoolFlags[requirement.Flag];
        }

        // PORTED_RVA: 0x47873bc
        protected override void OnAttach()
        {
            _flag.Changed += OnBoolFlagChanged;
        }

        // PORTED_RVA: 0x478744c
        private void OnBoolFlagChanged()
        {
            if (_flag.IsActive)
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x47874d0
        protected override void OnDetach()
        {
            _flag.Changed -= OnBoolFlagChanged;
        }
    }
}
