// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;

namespace Assets.Core.Game.Battle.Cats
{
    public class CatDescription : Description
    {
        // PORTED_RVA: 0x4be7ba0
        public string Name { get; }

        // PORTED_RVA: 0x4be7ba8
        public List<string> SpecialAnimations { get; }

        // PORTED_RVA: 0x4be7bb0
        public string Prefab { get; }

        // PORTED_RVA: 0x4be7bb8
        public IRequirement IsAvailable { get; }

        // PORTED_RVA: 0x4be7bc0
        public CatDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", "");
            SpecialAnimations = descrNode.GetStringList("special_animations");
            Prefab = descrNode.GetString("prefab", "");
            IsAvailable = FactoryManager.Factory.Build<IRequirement>(
                descrNode.GetNode("available_requirement").GetString("type", ""),
                new object[] { descrNode.GetNode("available_requirement") });
        }
    }
}
