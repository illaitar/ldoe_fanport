// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.StringArgumentRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class StringArgumentRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _argument;
        private readonly string _value;

        // PORTED_RVA: 0x4779788
        public StringArgumentRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _argument = global::Extensions.RawNodeExtension.GetString(descrNode, "argument", string.Empty);
            _value = global::Extensions.RawNodeExtension.GetString(descrNode, "value", string.Empty);
        }

        // PORTED_RVA: 0x4779870
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return arguments.GetString(_argument, string.Empty) == _value;
        }
    }
}
