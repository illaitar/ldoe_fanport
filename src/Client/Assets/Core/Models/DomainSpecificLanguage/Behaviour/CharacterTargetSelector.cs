// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.CharacterTargetSelector
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class CharacterTargetSelector : TargetSelector<CharacterTargetSelectorDescription>
    {
        // PORTED_RVA: 0x46782f0
        public CharacterTargetSelector(CharacterTargetSelectorDescription description)
            : base(description)
        {
        }

        // PORTED_RVA: 0x4678348
        public override void Update(double dt, Player player, LocationModel location, CharacterModel character)
        {
            _target = character;
        }
    }
}
