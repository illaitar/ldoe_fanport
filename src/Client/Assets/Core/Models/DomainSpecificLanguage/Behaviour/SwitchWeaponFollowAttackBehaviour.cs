// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.SwitchWeaponFollowAttackBehaviour
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class SwitchWeaponFollowAttackBehaviour : SwitchWeaponAttackPlayerBehaviour<SwitchWeaponFollowAttackDescription>
    {
        // PORTED_RVA: 0x467dcf8
        public override bool RunOnPlayerDeath
        {
            get { return false; }
        }

        // PORTED_RVA: 0x467dd00
        public SwitchWeaponFollowAttackBehaviour(SwitchWeaponFollowAttackDescription description)
            : base(description)
        {
        }

        // PORTED_RVA: 0x467dd58
        public override void Update(double dt, Player player, LocationModel location, CharacterModel character, BattleContext battleContext)
        {
            if (IsSkip)
            {
                return;
            }

            CharacterModel playerChar = player.Character;
            float distance = Vector3.Distance(playerChar.Position, character.Position);
            var health = playerChar.Stats["health"];

            _character = character;
            _location = location;
            _playerCharacter = playerChar;
            _player = player;

            if (!CheckPlayerDetected(distance, _character))
            {
                return;
            }

            if (health.GetAmount() <= 0.0)
            {
                return;
            }

            if (!character.States["default"].Activated)
            {
                return;
            }

            MakeAttackAction(_character, _playerCharacter, _player);
        }

        // PORTED_RVA: 0x467e144
        protected override bool CheckPlayerDetected(float distance, CharacterModel character)
        {
            return true;
        }
    }
}
