// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ArgumentBoolRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ArgumentBoolRequirement : Requirement
    {
        private readonly string _id;
        private readonly bool _value;

        // PORTED_RVA: 0x474e82c
        public ArgumentBoolRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _id = descrNode.GetString("id", "");
            _value = descrNode.GetBool("value", false);
        }

        // PORTED_RVA: 0x474e914
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return arguments.GetBool(_id, false) == _value;
        }
    }
}
