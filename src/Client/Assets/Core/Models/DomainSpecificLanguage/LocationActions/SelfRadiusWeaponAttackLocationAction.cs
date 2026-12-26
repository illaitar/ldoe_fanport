// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SelfRadiusWeaponAttackLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SelfRadiusWeaponAttackLocationAction : AoeWeaponAttackLocationAction<RadiusWeaponAttackLocationActionDescription>
    {
        public Vector3 AttackStartPosition
        {
            // PORTED_RVA: 0x459add8
            get;
            // PORTED_RVA: 0x459ade8
            private set;
        }

        // PORTED_RVA: 0x459adf8
        public SelfRadiusWeaponAttackLocationAction(
            RadiusWeaponAttackLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x459ae70
        protected override void OnInit()
        {
            base.OnInit();
            float shiftX = (float)Description.ShiftX.Generate(Character, Character.Context.Arguments);
            float shiftZ = (float)Description.ShiftZ.Generate(Character, Character.Context.Arguments);
            AttackStartPosition = Character.Position + Quaternion.Euler(Character.Rotation) * new Vector3(shiftX, 0f, shiftZ);
        }

        // PORTED_RVA: 0x459b0d0
        protected override IEnumerable<CharacterModel> FindEnemies(Vector3 sourcePosition, WeaponDescription _, int __)
        {
            CharacterModel player = _context.Player.Character;
            if (CheckEnemy(player) && CheckDistance(player.Position, AttackStartPosition, Description.Radius * Description.Radius, player))
            {
                yield return player;
            }
        }

        // PORTED_RVA: 0x459b184
        protected override void HitBehaviour(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, bool critical)
        {
            weaponDescription.SelfReward.Award(Character, WeaponAttackArguments);
            base.HitBehaviour(sourcePosition, weaponDescription, hitState, critical);
        }

        // PORTED_RVA: 0x459b2c0
        protected override void HitAttackSelfReward(WeaponDescription weaponDescription, int damage, global::Assets.Core.Models.Arguments.Arguments arguments)
        {
        }

        // PORTED_RVA: 0x459b2c4
        protected override float GetRadius()
        {
            return Description.Radius;
        }
    }
}
