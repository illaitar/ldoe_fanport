// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerPerkMaxGradeRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.PlayerPerks;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class PlayerPerkMaxGradeRequirementObserver : RequirementObserver<PlayerPerkMaxGradeRequirement>
    {
        // PORTED_RVA: 0x47bc1d8
        public PlayerPerkMaxGradeRequirementObserver(IEntity entity, PlayerPerkMaxGradeRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47bc238
        protected override void OnAttach()
        {
            _entity.Context.Player.Perks[_requirement.Perk].Upgraded += OnPerkUpgraded;
        }

        // PORTED_RVA: 0x47bc364
        private void OnPerkUpgraded(PlayerPerk perk)
        {
            if (_requirement.Check(_entity))
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x47bc3f4
        protected override void OnDetach()
        {
            _entity.Context.Player.Perks[_requirement.Perk].Upgraded -= OnPerkUpgraded;
        }
    }
}
