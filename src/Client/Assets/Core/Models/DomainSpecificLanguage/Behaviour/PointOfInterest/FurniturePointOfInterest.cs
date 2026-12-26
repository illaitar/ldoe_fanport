// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.FurniturePointOfInterest
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class FurniturePointOfInterest : PointOfInterest
    {
        // PORTED_RVA: 0x46ac354
        public string Furniture { get; }

        // PORTED_RVA: 0x46ac35c
        public FurniturePointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Furniture = descrNode.GetString("furniture", string.Empty);
        }

        // PORTED_RVA: 0x46ac40c
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            IFurnitureBuilding building = location.BuilderModel.Furnitures.GetById(Furniture).FirstOrDefault();
            if (building == null)
            {
                return Vector3.zero;
            }
            return building.GetProperty<IPrimitiveProperty<Vector3>>("position").Value + Vector2Extension.RotateVector(_offset, StructureView.GetBuildingAngle(building.RotationIndex));
        }

        // PORTED_RVA: 0x46ac7b0
        protected override Vector3 GetOffset(Player player, LocationModel location, CharacterModel owner, IArguments arguments)
        {
            return Vector3.zero;
        }
    }
}
