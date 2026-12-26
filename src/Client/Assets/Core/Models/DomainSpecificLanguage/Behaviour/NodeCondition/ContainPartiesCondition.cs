// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ContainPartiesCondition
using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ContainPartiesCondition : BehaviourNodeCondition<ContainPartiesConditionDescription>
    {
        // PORTED_RVA: 0x46bb764
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return _description.Parties.ContainsAny(behaviourOwner.Parties);
        }

        // PORTED_RVA: 0x46bb7c4
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46bb7c8
        public ContainPartiesCondition()
        {
        }
    }
}
