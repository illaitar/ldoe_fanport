// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PlayerTargetSelector
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class PlayerTargetSelector : TargetSelector<PlayerTargetSelectorDescription>
    {
        // PORTED_RVA: 0x467a73c
        public PlayerTargetSelector(PlayerTargetSelectorDescription description)
            : base(description)
        {
        }

        // PORTED_RVA: 0x467a794
        public override void Update(double dt, Player player, LocationModel location, CharacterModel character)
        {
            if (Target == null || Target.Stats["health"].GetAmount() <= 0.0)
            {
                _target = player.Character;
            }
        }
    }
}
