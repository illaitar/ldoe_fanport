// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlatformRequirement
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlatformRequirement : Requirement
    {
        private readonly string _platform;

        // PORTED_RVA: 0x476d2f4
        public PlatformRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _platform = descrNode.GetString("platform", "");
        }

        // PORTED_RVA: 0x476d3a4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return Platform.CurrentName == _platform;
        }
    }
}
