// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.DeferredPlayerCharacterTargetSelector
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class DeferredPlayerCharacterTargetSelector : TargetSelector<DeferredPlayerCharacterTargetSelectorDescription>
    {
        private readonly Timer _timer;

        // PORTED_RVA: 0x4678aa0
        public DeferredPlayerCharacterTargetSelector(DeferredPlayerCharacterTargetSelectorDescription description)
            : base(description)
        {
            _timer = new Timer(0.1f);
        }

        // PORTED_RVA: 0x4678b38
        public override void Update(double dt, Player player, LocationModel location, CharacterModel character)
        {
            Target = null;
            if (!character.TargetPlayer)
            {
                _timer.Update(dt);
                if (_timer.IsCompleted)
                {
                    character.SetPlayerTarget();
                    _timer.Restart();
                }

                return;
            }

            Target = location.PlayerCharacter;
        }
    }
}
