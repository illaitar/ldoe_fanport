// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CharacterStatsRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CharacterStatsRequirement : Requirement
    {
        // PORTED_RVA: 0x4755768
        public string Stat { get; }

        // PORTED_RVA: 0x4755770
        public double Amount { get; }

        // PORTED_RVA: 0x4755778
        public CharacterStatsRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Stat = descrNode.GetString("stat", "");
            Amount = descrNode.GetDouble("amount", 0d);
        }

        // PORTED_RVA: 0x475585c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IResourceCollection>("stats")[Stat].GetAmount() >= Amount;
        }
    }
}
