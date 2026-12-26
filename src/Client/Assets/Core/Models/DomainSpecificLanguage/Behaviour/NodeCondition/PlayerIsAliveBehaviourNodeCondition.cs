// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerIsAliveBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerIsAliveBehaviourNodeCondition : BehaviourNodeCondition<PlayerIsAliveBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c7140
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return player.Character != null && !player.Character.IsDead;
        }

        // PORTED_RVA: 0x46c714c
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c7150
        public PlayerIsAliveBehaviourNodeCondition()
        {
        }
    }
}
