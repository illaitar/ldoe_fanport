// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AoeWithinRandomRangeWeaponAttackLocationAction
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class AoeWithinRandomRangeWeaponAttackLocationAction : AoeWeaponAttackLocationAction<AoeWithinRandomRangeWeaponAttackLocationActionDescription>
    {
        public Vector3 Point
        {
            // PORTED_RVA: 0x451beb4
            get;
            // PORTED_RVA: 0x451bec4
            private set;
        }

        // PORTED_RVA: 0x451bed4
        public AoeWithinRandomRangeWeaponAttackLocationAction(
            AoeWithinRandomRangeWeaponAttackLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x451bf4c
        protected override void OnInit()
        {
            base.OnInit();
            Point = GeneratePoint(GetTargetPosition());
        }

        // PORTED_RVA: 0x451bfc0
        private Vector3 GeneratePoint(Vector3 startPosition)
        {
            int angle = UnityEngine.Random.Range(0, 360);
            Vector3 direction = (Quaternion.Euler(Vector3.up * angle) * Vector3.right).normalized;
            float distance = UnityEngine.Random.Range(Description.DistanceRange[0], Description.DistanceRange[1]);
            return startPosition + direction * distance;
        }

        // PORTED_RVA: 0x451c234
        protected override void HitBehaviour(
            Vector3 sourcePosition,
            WeaponDescription weaponDescription,
            int hitState,
            bool critical)
        {
            RunAdditionalAction();
            base.HitBehaviour(sourcePosition, weaponDescription, hitState, critical);
        }

        // PORTED_RVA: 0x451c2d4
        private void RunAdditionalAction()
        {
            if (string.IsNullOrEmpty(Description.TraceActionId))
            {
                return;
            }

            SpawnCircleTraceLocationActionDescription traceDesc = _context.References.LocationActions.Get<SpawnCircleTraceLocationActionDescription>(Description.TraceActionId);
            SpawnCircleTraceLocationAction traceAction = new SpawnCircleTraceLocationAction(traceDesc, _context, Character, Character.CurrentTarget.Item);
            traceAction.OverrideCenter(Point);
            _context.LocationModel.Actions.AddAction(traceAction);
        }

        // PORTED_RVA: 0x451c434
        protected override IEnumerable<CharacterModel> FindEnemies(Vector3 _, WeaponDescription __, int ___)
        {
            float sqrRadius = Description.ShellRadius * Description.ShellRadius;
            foreach (CharacterModel character in AttackHelper.GetAllCharacters(_context.LocationModel))
            {
                if (CheckEnemy(character) && CheckDistance(character.Position, Point, sqrRadius, character))
                {
                    yield return character;
                }
            }
        }

        // PORTED_RVA: 0x451c4e8
        protected override float GetRadius()
        {
            return Description.ShellRadius;
        }
    }
}
