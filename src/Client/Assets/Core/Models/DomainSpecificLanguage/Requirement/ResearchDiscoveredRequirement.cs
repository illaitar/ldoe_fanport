// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ResearchDiscoveredRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ResearchDiscoveredRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _research;

        // PORTED_RVA: 0x47757c4
        public ResearchDiscoveredRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _research = global::Extensions.RawNodeExtension.GetString(descrNode, "research", string.Empty);
        }

        // PORTED_RVA: 0x4775874
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return GetResearch(entity).Discovered;
        }

        // PORTED_RVA: 0x4775928
        public global::Assets.Core.Models.Research.IResearch GetResearch(global::Assets.Core.Models.Entity.IEntity entity)
        {
            return entity.Get<global::Assets.Core.Models.Research.IResearches>("researches")[_research];
        }
    }
}
