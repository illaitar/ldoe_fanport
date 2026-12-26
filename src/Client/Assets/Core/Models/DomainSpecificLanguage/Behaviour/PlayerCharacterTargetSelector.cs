// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PlayerCharacterTargetSelector
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class PlayerCharacterTargetSelector : TargetSelector<PlayerCharacterTargetSelectorDescription>
    {
        // PORTED_RVA: 0x467a6c8
        public PlayerCharacterTargetSelector(PlayerCharacterTargetSelectorDescription description)
            : base(description)
        {
        }

        // PORTED_RVA: 0x467a720
        public override void Update(double dt, Player player, LocationModel location, CharacterModel character)
        {
            _target = player.Character;
        }
    }
}
