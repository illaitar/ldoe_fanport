// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.RectangularAttackLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class RectangularAttackLocationAction : AoeWeaponAttackLocationAction<RectangularWeaponAttackLocationActionDescription>
    {
        private Vector3 _pointA;
        private Vector3 _pointB;
        private Vector3 _pointC;
        private Vector3 _pointD;

        public Vector3 AttackStartPosition
        {
            // PORTED_RVA: 0x45943b0
            get;
            // PORTED_RVA: 0x45943c0
            private set;
        }

        public Vector3 AttackRotation
        {
            // PORTED_RVA: 0x45943d0
            get;
            // PORTED_RVA: 0x45943e0
            private set;
        }

        // PORTED_RVA: 0x45943f0
        public RectangularAttackLocationAction(
            RectangularWeaponAttackLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4594468
        protected override void OnInit()
        {
            base.OnInit();
            float rotationShift = (float)Description.RotationShift.Generate(Character, Character.Context.Arguments);
            float shiftX = (float)Description.ShiftX.Generate(Character, Character.Context.Arguments);
            float shiftZ = (float)Description.ShiftZ.Generate(Character, Character.Context.Arguments);
            AttackStartPosition = Character.Position + Quaternion.Euler(Character.Rotation) * new Vector3(shiftX, 0f, shiftZ);
            AttackRotation = Character.Rotation + new Vector3(0f, rotationShift, 0f);
            CalculateRectanglePoints();
        }

        // PORTED_RVA: 0x45948e4
        protected override float GetRadius()
        {
            return 0f;
        }

        // PORTED_RVA: 0x45948ec
        protected override IEnumerable<CharacterModel> FindEnemies(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState)
        {
            IEnumerable<CharacterModel> characters = Description.HitPlayer
                ? AttackHelper.GetAllCharacters(_context.LocationModel)
                : _context.LocationModel.Characters;

            foreach (CharacterModel enemy in GetCharactersInsideBounds(characters))
            {
                if (CheckEnemy(enemy))
                {
                    yield return enemy;
                }
            }
        }

        // PORTED_RVA: 0x45949a0
        private IEnumerable<CharacterModel> GetCharactersInsideBounds(IEnumerable<CharacterModel> characters)
        {
            return characters.Where(character => CheckPointInsideRectangle(character.Bounds.center));
        }

        // PORTED_RVA: 0x4594798
        private void CalculateRectanglePoints()
        {
            float angle = MathHelper.ToRadians(AttackRotation.y);
            float cos = (float)Math.Cos(angle);
            float sin = (float)Math.Sin(angle);
            float startX = AttackStartPosition.x;
            float startZ = AttackStartPosition.z;
            float thickness = Description.Thickness;
            float maxDistance = Description.MaxDistance;

            _pointA = new Vector3(startX - thickness * cos, 0f, startZ + thickness * sin);
            _pointB = new Vector3(startX + thickness * cos, 0f, startZ - thickness * sin);
            _pointC = new Vector3(startX - thickness * cos + maxDistance * sin, 0f, startZ + thickness * sin + maxDistance * cos);
            _pointD = new Vector3(startX + thickness * cos + maxDistance * sin, 0f, startZ - thickness * sin + maxDistance * cos);
        }

        // PORTED_RVA: 0x4594a44
        private bool CheckPointInsideRectangle(Vector3 targetPosition)
        {
            float crossCD = (targetPosition.x - _pointC.x) * (_pointD.z - _pointC.z) - (targetPosition.z - _pointC.z) * (_pointD.x - _pointC.x);
            float crossAC = (targetPosition.x - _pointA.x) * (_pointC.z - _pointA.z) - (targetPosition.z - _pointA.z) * (_pointC.x - _pointA.x);
            float crossBA = (targetPosition.x - _pointB.x) * (_pointA.z - _pointB.z) - (targetPosition.z - _pointB.z) * (_pointA.x - _pointB.x);
            float crossDB = (_pointB.z - _pointD.z) * (targetPosition.x - _pointD.x) - (targetPosition.z - _pointD.z) * (_pointB.x - _pointD.x);
            return crossCD >= 0f && crossAC >= 0f && crossBA >= 0f && crossDB >= 0f;
        }
    }
}
