// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NullBehaviour
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class NullBehaviour : Behaviour<NullBehaviourDescription>
    {
        // PORTED_RVA: 0x467a424
        public override bool RunOnPlayerDeath => false;

        // PORTED_RVA: 0x467a42c
        public NullBehaviour(NullBehaviourDescription description)
            : base(description)
        {
        }

        // PORTED_RVA: 0x467a484
        public override void Update(double dt, Player player, LocationModel location, CharacterModel character, BattleContext battleContext)
        {
        }
    }
}
