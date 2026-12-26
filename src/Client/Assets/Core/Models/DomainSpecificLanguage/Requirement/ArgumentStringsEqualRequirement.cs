// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ArgumentStringsEqualRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ArgumentStringsEqualRequirement : Requirement
    {
        private readonly string _string1Argument;
        private readonly string _string2Argument;

        // PORTED_RVA: 0x474eee8
        public ArgumentStringsEqualRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _string1Argument = descrNode.GetString("string_1_argument", "");
            _string2Argument = descrNode.GetString("string_2_argument", "");
        }

        // PORTED_RVA: 0x474efd4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return arguments.GetString(_string1Argument, "") == arguments.GetString(_string2Argument, "");
        }
    }
}
