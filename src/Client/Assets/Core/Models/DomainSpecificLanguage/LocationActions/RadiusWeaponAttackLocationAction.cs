// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.RadiusWeaponAttackLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class RadiusWeaponAttackLocationAction : AoeWeaponAttackLocationAction<RadiusWeaponAttackLocationActionDescription>
    {
        public Vector3 AttackStartPosition
        {
            // PORTED_RVA: 0x4593734
            get;
            // PORTED_RVA: 0x4593744
            private set;
        }

        // PORTED_RVA: 0x4593754
        public RadiusWeaponAttackLocationAction(
            RadiusWeaponAttackLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45937cc
        protected override void OnInit()
        {
            base.OnInit();
            float shiftX = (float)Description.ShiftX.Generate(Character, Character.Context.Arguments);
            float shiftZ = (float)Description.ShiftZ.Generate(Character, Character.Context.Arguments);
            AttackStartPosition = Character.Position + Quaternion.Euler(Character.Rotation) * new Vector3(shiftX, 0f, shiftZ);
        }

        // PORTED_RVA: 0x4593a2c
        protected override IEnumerable<CharacterModel> FindEnemies(Vector3 sourcePosition, WeaponDescription _, int __)
        {
            float sqrRadius = Description.Radius * Description.Radius;
            foreach (CharacterModel enemy in AttackHelper.GetAllCharacters(_context.LocationModel))
            {
                if (CheckEnemy(enemy) && CheckDistance(enemy.Position, AttackStartPosition, sqrRadius, enemy))
                {
                    yield return enemy;
                }
            }
        }

        // PORTED_RVA: 0x4593ae0
        protected override float GetRadius()
        {
            return Description.Radius;
        }
    }
}
