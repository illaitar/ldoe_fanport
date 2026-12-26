// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerInsideLocationRequirementObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class PlayerInsideLocationRequirementObserver : RequirementObserver<InsideLocationRequirement>
    {
        // PORTED_RVA: 0x47b9f94
        public PlayerInsideLocationRequirementObserver(IEntity entity, InsideLocationRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b9ff4
        protected override void OnAttach()
        {
            _entity.Context.Player.GlobalMapMovement.Changed += CheckRequirement;
        }

        // PORTED_RVA: 0x47ba100
        protected override void OnDetach()
        {
            _entity.Context.Player.GlobalMapMovement.Changed -= CheckRequirement;
        }

        // PORTED_RVA: 0x47ba20c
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
    }
}
