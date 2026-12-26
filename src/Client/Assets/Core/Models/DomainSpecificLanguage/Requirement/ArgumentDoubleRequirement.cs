// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ArgumentDoubleRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ArgumentDoubleRequirement : Requirement
    {
        private readonly string _id;
        private readonly double _value;

        // PORTED_RVA: 0x474e9d8
        public ArgumentDoubleRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _id = descrNode.GetString("id", "");
            _value = descrNode.GetDouble("value", 0d);
        }

        // PORTED_RVA: 0x474eabc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return arguments.GetDouble(_id, 0d) == _value;
        }
    }
}
