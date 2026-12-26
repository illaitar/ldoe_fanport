// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ResearchRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ResearchRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _research;

        // PORTED_RVA: 0x4775a80
        public ResearchRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _research = global::Extensions.RawNodeExtension.GetString(descrNode, "research", string.Empty);
        }

        // PORTED_RVA: 0x4775b30
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return GetResearch(entity).Description.Requirement.Check(entity, arguments);
        }

        // PORTED_RVA: 0x4775ce0
        public global::Assets.Core.Models.Research.IResearch GetResearch(global::Assets.Core.Models.Entity.IEntity entity)
        {
            return entity.Get<global::Assets.Core.Models.Research.IResearches>("researches")[_research];
        }
    }
}
