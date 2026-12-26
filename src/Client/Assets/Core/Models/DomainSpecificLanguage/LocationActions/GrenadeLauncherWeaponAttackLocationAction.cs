// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.GrenadeLauncherWeaponAttackLocationAction
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class GrenadeLauncherWeaponAttackLocationAction : RadiusWeaponAttackLocationAction
    {
        public Vector3 StartPoint
        {
            // PORTED_RVA: 0x4562668
            get;
            // PORTED_RVA: 0x4562678
            private set;
        }

        public bool BlankShot
        {
            // PORTED_RVA: 0x4562688
            get;
            // PORTED_RVA: 0x4562690
            private set;
        }

        public bool ShellDrown
        {
            // PORTED_RVA: 0x4562698
            get;
            // PORTED_RVA: 0x45626a0
            private set;
        }

        // PORTED_RVA: 0x4562188
        public GrenadeLauncherWeaponAttackLocationAction(RadiusWeaponAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45621c0
        protected override void OnInit()
        {
            base.OnInit();
            StartPoint = Character.Position + Quaternion.Euler(Character.Rotation) * Vector3.forward * GetAttackRange();
            BlankShot = CheckWalls(GetTargetPosition(), Character.Position);
            int layerMask = LayerMask.GetMask("Default");
            if (Physics.Raycast(StartPoint + Vector3.up, Vector3.down, out _, 2f, layerMask))
            {
                ShellDrown = true;
            }
        }

        // PORTED_RVA: 0x45626a8
        protected override void FollowRotation()
        {
        }

        // PORTED_RVA: 0x45626ac
        protected override bool HasCritical()
        {
            return false;
        }

        // PORTED_RVA: 0x45626b4
        protected override bool CheckBlankHit()
        {
            return false;
        }

        // PORTED_RVA: 0x45626bc
        protected override bool HasTarget()
        {
            return _location.Actions.IsRunning;
        }

        // PORTED_RVA: 0x45626e0
        public override Vector3 GetTargetPosition()
        {
            if (!HasAnyTarget)
            {
                return StartPoint;
            }

            if (DamageableTarget == null)
            {
                return Target.Position;
            }

            if (DamageableTarget is LocationObjectModel model && model.TryGetProperty<IPrimitiveProperty<Transform>>("follow_target_transform", out _))
            {
                throw new System.NullReferenceException();
            }

            return DamageableTarget.Position;
        }

        // PORTED_RVA: 0x4562764
        protected override void HitBehaviour(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, bool critical)
        {
            if (ShellDrown)
            {
                Arguments.Arguments args = new Arguments.Arguments();
                args.AddEntity("location", _context.LocationModel);
                LocationObjectModel found = _context.LocationModel.FindObjectWithInventory(StartPoint);
                if (found != null)
                {
                    args.AddObject("location_object", found);
                }

                _context.References.Rewards[Description.WaterExplosionReward].Reward.Award(_context.LocationModel, args);
                return;
            }

            _targets = GetTargetsForHit(sourcePosition, weaponDescription, hitState);
            HashSet<CharacterModel> filteredSelfTargets = new HashSet<CharacterModel>(weaponDescription.SelfRewardFilter.GetFilteredOutCharacters(_targets));
            foreach (CharacterModel target in _targets)
            {
                int state = _weaponDescription.HitStates.HitStates[_weaponDescription.HitStates.GetCurrentHitState()];
                HitTargetBehaviour(target, sourcePosition, weaponDescription, state, critical, filteredSelfTargets.Contains(target));
            }

            if (Description.AllCharacter)
            {
                HitResourceObjects();
            }
        }

        // PORTED_RVA: 0x4562d3c
        protected override IEnumerable<CharacterModel> FindEnemies(Vector3 _, WeaponDescription __, int ___)
        {
            if (ShellDrown)
            {
                yield break;
            }

            float sqrRadius = Description.Radius * Description.Radius;
            Vector3 targetPos = GetTargetPosition();
            foreach (CharacterModel character in AttackHelper.GetAllCharacters(_context.LocationModel))
            {
                if (CheckTarget(character, targetPos, sqrRadius))
                {
                    yield return character;
                }
            }
        }
    }
}
