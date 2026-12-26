// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.ClosestFurnitureBuildingPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class ClosestFurnitureBuildingPointOfInterest : WrappedPointOfInterest
    {
        private readonly string _building;

        // PORTED_RVA: 0x46a8c20
        public ClosestFurnitureBuildingPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _building = descrNode.GetString("building", string.Empty);
        }

        // PORTED_RVA: 0x46a8cac
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 origin = _point.Generate(player, location, owner, arguments);
            float minSqrDist = float.MaxValue;
            IFurnitureBuilding closest = null;
            foreach (IFurnitureBuilding furniture in location.BuilderModel.Furnitures)
            {
                if (furniture.FurnitureDescription.Id == _building)
                {
                    Vector3 pos = GetWorldPosition(location, furniture.X, furniture.Y, furniture);
                    float sqrDist = (origin - pos).sqrMagnitude;
                    if (sqrDist < minSqrDist)
                    {
                        minSqrDist = sqrDist;
                        closest = furniture;
                    }
                }
            }

            if (closest == null)
            {
                return Vector3.positiveInfinity;
            }
            return GetWorldPosition(location, closest.X, closest.Y, closest);
        }

        // PORTED_RVA: 0x46a955c
        protected override Vector3 GetOffset(Player player, LocationModel location, CharacterModel owner, IArguments arguments)
        {
            return Vector3.zero;
        }

        // PORTED_RVA: 0x46a93f4
        private Vector3 GetWorldPosition(LocationModel locationModel, int x, int z, IFurnitureBuilding furnitureBuilding)
        {
            return locationModel.Description.GridPointToReal(x, z) + Vector2Extension.RotateVector(_offset, StructureView.GetBuildingAngle(furnitureBuilding.RotationIndex));
        }
    }
}
