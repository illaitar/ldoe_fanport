// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.NotRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class NotRequirement : Requirement
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x476b1bc
        public IRequirement Requirement => _requirement;

        // PORTED_RVA: 0x476b03c
        public NotRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
        }

        // PORTED_RVA: 0x476b0f8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return !_requirement.Check(entity, arguments);
        }

        // PORTED_RVA: 0x476b1c4
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            return ((Requirement)_requirement).Validate(references, logFunc, new Dictionary<string, object>(args));
        }
    }
}
