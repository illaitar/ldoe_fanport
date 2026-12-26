// PORTED_CLASS: Core.Models.LocationActions.ObjectAttack.LocationObjectRadiusAttackAction
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ObjectAttack;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Core.Models.LocationActions.ObjectAttack
{
    public class LocationObjectRadiusAttackAction : LocationObjectAoeAttackAction
    {
        // PORTED_RVA: 0x570e43c
        public float AttackDamageTime => _weaponDescription.AttackDamageTime;

        // PORTED_RVA: 0x570e454
        public LocationObjectRadiusAttackAction(
            LocationObjectAttackActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target) : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x570e458
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x570e45c
        protected override List<CharacterModel> FindEnemies(Vector3 sourcePosition)
        {
            List<CharacterModel> enemies = new List<CharacterModel>();
            float radius = GetRadius();
            float sqrRadius = radius * radius;

            CharacterModel playerCharacter = _context.Player.Character;
            if (CheckTarget(playerCharacter, sourcePosition, sqrRadius))
            {
                enemies.Add(playerCharacter);
            }

            foreach (CharacterModel character in _context.LocationModel.Characters)
            {
                if (CheckTarget(character, sourcePosition, sqrRadius))
                {
                    enemies.Add(character);
                }
            }

            return enemies;
        }

        // PORTED_RVA: 0x570e864
        public float GetRadius()
        {
            return _weaponDescription.GetStat("radius", _context.Player);
        }
    }
}
