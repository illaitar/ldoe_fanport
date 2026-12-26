// PORTED_CLASS: Assets.Core.Models.Builder.Building.FurnitureBuildingDescription
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Models.Builder.FoundamentChecker;
using Assets.Core.Models.Builder.WallChecker;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Builder.Building
{
    public abstract class FurnitureBuildingDescription : BuildingDescription, IFurnitureBuildingDescription, IBuildingDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly HashSet<string> _tags;

        // PORTED_RVA: 0x5eecafc
        public int SizeX { get; }

        // PORTED_RVA: 0x5eecb04
        public int SizeZ { get; }

        // PORTED_RVA: 0x5eecb0c
        public IAmount MaxAmount { get; }

        // PORTED_RVA: 0x5eecb14
        public bool GetRound { get; }

        // PORTED_RVA: 0x5eecb1c
        public bool IsLittle { get; }

        // PORTED_RVA: 0x5eecb24
        public bool IsWalkable { get; }

        // PORTED_RVA: 0x5eecb2c
        public IFoundamentChecker FoundamentChecker { get; }

        // PORTED_RVA: 0x5eecb34
        public IWallChecker WallChecker { get; }

        // PORTED_RVA: 0x5eecb3c
        public IRequirement PickUpRequirement { get; }

        // PORTED_RVA: 0x5eecb44
        public IRequirement NothingInsideRequirement { get; }

        // PORTED_RVA: 0x5eecb4c
        public IRequirement UseRequirement { get; }

        // PORTED_RVA: 0x5eecb54
        public string HpBarTrigger { get; }

        // PORTED_RVA: 0x5eecb5c
        public float HpBarOffset { get; }

        // PORTED_RVA: 0x5eecb64
        public string Name { get; }

        // PORTED_RVA: 0x5eecb6c
        public string Description { get; }

        // PORTED_RVA: 0x5eecb74
        public string Specialization { get; }

        // PORTED_RVA: 0x5ee7fe0
        protected FurnitureBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IsLittle = descrNode.GetBool("is_little", false);
            IsWalkable = descrNode.GetBool("is_walkable", false);
            GetRound = descrNode.GetBool("get_round", false);
            SizeX = descrNode.GetInt("size_x", 0);
            SizeZ = descrNode.GetInt("size_z", 0);
            MaxAmount = BuildTypedDescription<IAmount>(descrNode.GetValue("max_amount", (object)1));
            FoundamentChecker = BuildTypedDescription<IFoundamentChecker>(descrNode.TryGetNode("foundament_checker"));
            WallChecker = BuildTypedDescription<IWallChecker>(descrNode.TryGetNode("wall_checker"));
            PickUpRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("pick_up_requirement"));
            NothingInsideRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("nothing_inside_requirement"));
            UseRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("use_requirement"));
            HpBarTrigger = descrNode.GetString("hp_bar_trigger", string.Empty);
            HpBarOffset = descrNode.GetFloat("hp_bar_offset", 1.5f);
            Name = descrNode.GetString("name", string.Empty);
            Description = descrNode.GetString("description", string.Empty);
            Specialization = descrNode.GetString("specialization", string.Empty);
            _tags = descrNode.GetHashSetString("tags", Consts.EmptyStringHashSet);
        }

        // PORTED_RVA: 0x5eecb7c
        public bool ContainsAnyTag(ICollection<string> tags)
        {
            return _tags.ContainsAny(tags);
        }

        // PORTED_RVA: 0x5eecbd4
        public bool ContainsTag(string tag)
        {
            return _tags.Contains(tag);
        }

        // PORTED_RVA: 0x5eecc2c
        public RectInt CalcNecessaryPlace(int x, int z, int rotationIndex)
        {
            if (SizeX == SizeZ)
            {
                return new RectInt(x, z, SizeX, SizeZ);
            }

            return rotationIndex switch
            {
                1 => new RectInt(x, z - SizeX + 1, SizeZ, SizeX),
                2 => new RectInt(x - SizeX + 1, z - SizeZ + 1, SizeX, SizeZ),
                3 => new RectInt(x - SizeZ + 1, z, SizeZ, SizeX),
                _ => new RectInt(x, z, SizeX, SizeZ),
            };
        }
    }
}
