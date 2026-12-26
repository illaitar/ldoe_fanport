// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ArgumentLongRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ArgumentLongRequirement : Requirement
    {
        private readonly string _id;
        private readonly long _value;

        // PORTED_RVA: 0x474eb7c
        public ArgumentLongRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _id = descrNode.GetString("id", "");
            _value = descrNode.GetLong("value", 0L);
        }

        // PORTED_RVA: 0x474ec60
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return arguments.GetLong(_id, 0L) == _value;
        }
    }
}
