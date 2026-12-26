// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BombardierWeaponAttackLocationAction
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BombardierWeaponAttackLocationAction : AoeWeaponAttackLocationAction<BombardierWeaponAttackLocationActionDescription>
    {
        public List<Vector3> Zones
        {
            // PORTED_RVA: 0x45254d0
            get;
            // PORTED_RVA: 0x45254d8
            private set;
        }

        // PORTED_RVA: 0x45254e8
        public BombardierWeaponAttackLocationAction(
            BombardierWeaponAttackLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4525560
        protected override void OnInit()
        {
            base.OnInit();
            Zones = GenerateZones(GetTargetPosition());
        }

        // PORTED_RVA: 0x45255d4
        private List<Vector3> GenerateZones(Vector3 startPosition)
        {
            List<Vector3> zones = new List<Vector3>();
            int stepAngle = Description.Amount != 0 ? 360 / Description.Amount : 0;
            for (int i = 0; i < Description.Amount; i++)
            {
                Vector3 dir = (Quaternion.Euler(Vector3.up * (stepAngle * i)) * Vector3.right).normalized;
                float dist = UnityEngine.Random.Range(Description.DistanceRange[0], Description.DistanceRange[1]);
                zones.Add(startPosition + dir * dist);
            }

            return zones;
        }

        // PORTED_RVA: 0x4525934
        protected override IEnumerable<CharacterModel> FindEnemies(Vector3 _, WeaponDescription __, int ___)
        {
            float sqrRadius = Description.ShellRadius * Description.ShellRadius;
            foreach (Vector3 zone in Zones)
            {
                foreach (CharacterModel character in AttackHelper.GetAllCharacters(_location))
                {
                    if (CheckEnemy(character) && CheckDistance(character.Position, zone, sqrRadius, character))
                    {
                        yield return character;
                    }
                }
            }
        }

        // PORTED_RVA: 0x45259e8
        protected override float GetRadius()
        {
            return Description.ShellRadius;
        }
    }
}
