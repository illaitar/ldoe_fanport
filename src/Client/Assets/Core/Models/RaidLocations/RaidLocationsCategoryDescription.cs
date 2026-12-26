// PORTED_CLASS: Assets.Core.Models.RaidLocations.RaidLocationsCategoryDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.RaidLocations
{
    public class RaidLocationsCategoryDescription
    {
        private readonly string _id;
        private readonly int _count;
        private readonly IRequirement _requirement;
        private readonly RaidLocationsCategoryCriterionDescription _criterion;

        // PORTED_RVA: 0x5c4d384
        public string Id => _id;

        // PORTED_RVA: 0x5c4d38c
        public int Count => _count;

        // PORTED_RVA: 0x5c4d394
        public IRequirement Requirement => _requirement;

        // PORTED_RVA: 0x5c4d39c
        public RaidLocationsCategoryCriterionDescription CriterionDescription => _criterion;

        // PORTED_RVA: 0x5c4d118
        public RaidLocationsCategoryDescription(IDictionary<string, object> descrNode)
        {
            _id = descrNode.GetString("id", "");
            _count = descrNode.GetInt("count", 0);
            _criterion = new RaidLocationsCategoryCriterionDescription("criterion", descrNode.TryGetNode("criterion"));
            IDictionary<string, object> reqNode = descrNode.GetNode("requirement");
            _requirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", ""), reqNode);
        }
    }
}
