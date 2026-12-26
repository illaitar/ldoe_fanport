// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.PlacingObjectsPhysicsBaseChecker
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public abstract class PlacingObjectsPhysicsBaseChecker : LocationObjectCheckerBase
    {
        private int? _layersToCheck;
        private readonly float _offset;
        private string[] _layerNames;

        // PORTED_RVA: 0x6058210
        protected PlacingObjectsPhysicsBaseChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _offset = descrNode.GetFloat("offset", 0.2f);
            _layerNames = descrNode.GetHashSetString("layers_to_check").ToArray();
        }

        // PORTED_RVA: 0x60633fc
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return CheckDropObject(context, (CharacterModel)owner);
        }

        // PORTED_RVA: 0x6063474
        private bool CheckDropObject(BattleContext context, CharacterModel character)
        {
            Quaternion quaternion = Quaternion.Euler(character.Rotation);
            Vector3 direction = quaternion * Vector3.forward;
            Vector3 size = GetPlaceableObjectSize(context, character);
            if (!_layersToCheck.HasValue)
            {
                _layersToCheck = LayerMask.GetMask(_layerNames);
            }
            int layerMask = _layersToCheck.Value;
            if (Physics.Raycast(character.Position, direction, size.z + _offset, layerMask))
            {
                return false;
            }
            if (Physics.OverlapBox(direction + character.Position, size * 0.5f, quaternion, layerMask).Length != 0)
            {
                return false;
            }
            if (CheckBorderPosition(context.LocationModel.Description, character.Position.x, character.Position.z))
            {
                LocationDescription description = context.LocationModel.Description;
                return description.MinBorderX == 0f && description.MaxBorderX == 0f;
            }
            return true;
        }

        protected abstract Vector3 GetPlaceableObjectSize(BattleContext context, CharacterModel character);

        // PORTED_RVA: 0x60637c0
        private bool CheckBorderPosition(LocationDescription locationDescription, float positionX, float positionZ)
        {
            if (positionX < locationDescription.MaxBorderX && positionX > locationDescription.MinBorderX && positionZ < locationDescription.MaxBorderZ)
            {
                return positionZ <= locationDescription.MinBorderZ;
            }
            return true;
        }
    }
}
