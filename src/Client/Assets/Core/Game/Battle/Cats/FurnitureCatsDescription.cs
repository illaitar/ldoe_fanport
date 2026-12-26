// PORTED_CLASS: Assets.Core.Game.Battle.Cats.FurnitureCatsDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;
using Assets.Core.Models.Description;

namespace Assets.Core.Game.Battle.Cats
{
    public class FurnitureCatsDescription : Description
    {
        // PORTED_RVA: 0x4bec0cc
        public Descriptions<CatDescription> Cats { get; }

        // PORTED_RVA: 0x4bec0d4
        public Descriptions<CatFurnitureSlotsDescription> DecorPlacements { get; }

        // PORTED_RVA: 0x4bec0dc
        public Descriptions<CatAnimationsDescription> CatAnimations { get; }

        // PORTED_RVA: 0x4bec0e4
        public string RandomModelId { get; }

        // PORTED_RVA: 0x4bec0ec
        public FurnitureCatsDescription(IDictionary<string, object> descrNode)
            : base("cats", descrNode)
        {
            Cats = CreateDescriptions<CatDescription>(descrNode.GetNode("cats"));
            DecorPlacements = CreateDescriptions<CatFurnitureSlotsDescription>(descrNode.GetNode("cat_furniture_placements"));
            CatAnimations = CreateDescriptions<CatAnimationsDescription>(descrNode.GetNode("cat_animations"));
            RandomModelId = descrNode.GetString("cat_placement_random_id", "");
        }
    }
}
