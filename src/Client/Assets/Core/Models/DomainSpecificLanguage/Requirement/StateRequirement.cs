// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.StateRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class StateRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x47793e8
        public string State { get; }

        // PORTED_RVA: 0x47793f0
        public StateRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            State = global::Extensions.RawNodeExtension.GetString(descrNode, "state", string.Empty);
        }

        // PORTED_RVA: 0x47794a0
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return entity.Get<global::Assets.Core.Models.States.IStates>("states")[State].Activated;
        }
    }
}
