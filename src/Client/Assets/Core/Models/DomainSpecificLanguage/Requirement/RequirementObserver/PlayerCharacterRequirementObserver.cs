// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerCharacterRequirementObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class PlayerCharacterRequirementObserver : WrappedRequirementObserver
    {
        // PORTED_RVA: 0x47b976c
        public PlayerCharacterRequirementObserver(IEntity entity, IWrappedRequirement requirement)
            : base(entity.Context.Player.Character, requirement)
        {
        }
    }
}
