// PORTED_CLASS: Assets.Core.Models.Location.BuildingFurnitureLocationDescription
using System;
using System.Collections.Generic;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Location
{
    public abstract class BuildingFurnitureLocationDescription : IBuildingFurnitureLocationDescription, ITyped
    {
        // PORTED_RVA: 0x5ced208
        public string Type { get; }

        // PORTED_RVA: 0x5ced210
        public string Id { get; }

        // PORTED_RVA: 0x5ced218
        public BuilderPlaceDescription Place { get; }

        // PORTED_RVA: 0x5ced228
        public ValueTuple<int, int> Position => Place.Position;

        // PORTED_RVA: 0x5ced230
        public int Rotation => Place.Rotation;

        // PORTED_RVA: 0x5ced238
        protected BuildingFurnitureLocationDescription(IDictionary<string, object> descrNode)
        {
            Type = descrNode.GetString("type", string.Empty);
            Id = descrNode.GetString("id", string.Empty);
            Place = new BuilderPlaceDescription(descrNode, out _);
        }
    }
}
