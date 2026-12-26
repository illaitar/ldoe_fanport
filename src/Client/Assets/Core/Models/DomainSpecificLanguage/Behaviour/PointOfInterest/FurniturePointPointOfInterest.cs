// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.FurniturePointPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class FurniturePointPointOfInterest : PointOfInterest
    {
        // PORTED_RVA: 0x46ac7f4
        public string Furniture { get; }

        // PORTED_RVA: 0x46ac7fc
        public string PointKey { get; }

        // PORTED_RVA: 0x46ac804
        public FurniturePointPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Furniture = descrNode.GetString("furniture", string.Empty);
            PointKey = descrNode.GetString("point_key", string.Empty);
        }

        // PORTED_RVA: 0x46ac8ec
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            if (!TryGetNearestFurniture(location, owner, out IBuilding building))
            {
                return Vector3.zero;
            }
            if (building.TryGetStructurePoint(PointKey, out Vector3 point))
            {
                return point;
            }
            return building.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
        }

        // PORTED_RVA: 0x46acb44
        private bool TryGetNearestFurniture(LocationModel location, CharacterModel owner, out IBuilding building)
        {
            building = null;
            float minSqrDist = float.MaxValue;
            foreach (IFurnitureBuilding furniture in location.BuilderModel.Furnitures.GetById(Furniture))
            {
                Vector3 pos = furniture.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
                float sqrDist = (pos - owner.Position).sqrMagnitude;
                if (sqrDist <= minSqrDist)
                {
                    building = furniture;
                    minSqrDist = sqrDist;
                }
            }
            return building != null;
        }
    }
}
