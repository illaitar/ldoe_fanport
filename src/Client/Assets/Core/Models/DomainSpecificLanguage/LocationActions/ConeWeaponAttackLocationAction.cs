// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ConeWeaponAttackLocationAction
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ConeWeaponAttackLocationAction : AoeWeaponAttackLocationAction<ConeWeaponAttackLocationActionDescription>
    {
        public Vector3 AttackStartPosition
        {
            // PORTED_RVA: 0x45416c8
            get;
            // PORTED_RVA: 0x45416d8
            private set;
        }

        public Vector3 AttackRotation
        {
            // PORTED_RVA: 0x45416e8
            get;
            // PORTED_RVA: 0x45416f8
            private set;
        }

        public float Radius
        {
            // PORTED_RVA: 0x4541708
            get;
            // PORTED_RVA: 0x4541710
            private set;
        }

        public float Angle
        {
            // PORTED_RVA: 0x4541718
            get;
            // PORTED_RVA: 0x4541720
            private set;
        }

        // PORTED_RVA: 0x45413c8
        public ConeWeaponAttackLocationAction(ConeWeaponAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4541728
        protected override void OnInit()
        {
            base.OnInit();
            WeaponAttackArguments.AddObject("inventory_stack", _weaponStack);
            Radius = (float)Description.Radius.Generate(Character, WeaponAttackArguments);
            Angle = (float)Description.Angle.Generate(Character, WeaponAttackArguments);
            double rotShift = Description.RotationShift.Generate(Character, Character.Context.Arguments);
            double shiftX = Description.ShiftX.Generate(Character, Character.Context.Arguments);
            double shiftZ = Description.ShiftZ.Generate(Character, Character.Context.Arguments);
            AttackStartPosition = Character.Position + Quaternion.Euler(Character.Rotation) * new Vector3((float)shiftX, 0f, (float)shiftZ);
            AttackRotation = Character.Rotation + new Vector3(0f, (float)rotShift, 0f);
            if (!Description.Interruptible)
            {
                Character.States["busy"].Activate(Character);
            }
        }

        // PORTED_RVA: 0x4541cb4
        protected override IEnumerable<CharacterModel> FindEnemies(Vector3 sourcePosition, WeaponDescription _, int __)
        {
            float sqrRadius = Radius * Radius;
            float halfAngle = Angle * 0.5f;
            foreach (CharacterModel character in AttackHelper.GetAllCharacters(_context.LocationModel))
            {
                if ((Description.AllCharacter || character == _context.Player.Character) && CheckTarget(character, sourcePosition, sqrRadius, halfAngle))
                {
                    yield return character;
                }
            }
        }

        // PORTED_RVA: 0x4541d68
        private bool CheckTarget(CharacterModel target, Vector3 sourcePosition, float sqrRadius, float halfAngle)
        {
            return CheckEnemy(target) && CheckDistance(target.Position, sourcePosition, sqrRadius) && CheckAngle(target, halfAngle) && (!Description.CheckWalls || !CheckWalls(target.Position, AttackStartPosition));
        }

        // PORTED_RVA: 0x4541ec4
        private bool CheckAngle(CharacterModel target, float halfAngle)
        {
            Vector3 forward = Quaternion.Euler(AttackRotation) * Vector3.forward;
            Vector3 direction = target.Position - AttackStartPosition;
            return Mathf.Abs(Vector2.Angle(new Vector2(forward.x, forward.z), new Vector2(direction.x, direction.z))) <= halfAngle;
        }

        // PORTED_RVA: 0x45420a8
        protected override float GetRadius()
        {
            return 0f;
        }

        // PORTED_RVA: 0x45420b0
        protected override void Disposed()
        {
            base.Disposed();
            if (!Description.Interruptible)
            {
                Character.States["busy"].Deactivate(Character);
            }
        }
    }
}
