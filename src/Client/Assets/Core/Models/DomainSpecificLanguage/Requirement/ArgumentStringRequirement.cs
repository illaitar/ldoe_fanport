// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ArgumentStringRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ArgumentStringRequirement : Requirement
    {
        private readonly string _id;
        private readonly string _value;

        // PORTED_RVA: 0x474ed20
        public ArgumentStringRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _id = descrNode.GetString("id", "");
            _value = descrNode.GetString("value", "");
        }

        // PORTED_RVA: 0x474ee0c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return arguments.GetString(_id, "") == _value;
        }
    }
}
