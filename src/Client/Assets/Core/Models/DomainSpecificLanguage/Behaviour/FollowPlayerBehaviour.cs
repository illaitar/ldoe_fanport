// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.FollowPlayerBehaviour
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class FollowPlayerBehaviour : AttackPlayerBehaviour<FollowPlayerBehaviourDescription>
    {
        private bool _statesActivated;

        // PORTED_RVA: 0x467a080
        public override bool RunOnPlayerDeath => false;

        // PORTED_RVA: 0x467a088
        public FollowPlayerBehaviour(FollowPlayerBehaviourDescription description)
            : base(description)
        {
        }

        // PORTED_RVA: 0x467a0e0
        public override void Update(double dt, Player player, LocationModel location, CharacterModel character, BattleContext battleContext)
        {
            if (IsSkip)
            {
                return;
            }

            if (!_statesActivated)
            {
                _statesActivated = true;
                ActivateStates(character);
            }

            base.Update(dt, player, location, character, battleContext);
        }

        // PORTED_RVA: 0x467a1b0
        private void ActivateStates(CharacterModel character)
        {
            foreach (string state in Description.ActivateStates)
            {
                character.States.Activate(state);
            }
        }

        // PORTED_RVA: 0x467a374
        public override void Reset()
        {
            _statesActivated = false;
            base.Reset();
        }

        // PORTED_RVA: 0x467a3c0
        protected override bool CheckPlayerDetected(float distance, CharacterModel character)
        {
            return true;
        }
    }
}
