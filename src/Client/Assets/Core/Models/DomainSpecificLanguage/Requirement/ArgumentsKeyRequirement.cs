// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ArgumentsKeyRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ArgumentsKeyRequirement : Requirement
    {
        private readonly string _key;

        // PORTED_RVA: 0x474f12c
        public ArgumentsKeyRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _key = descrNode.GetString("key", "");
        }

        // PORTED_RVA: 0x474f1e0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return arguments.ContainsKey(_key);
        }
    }
}
