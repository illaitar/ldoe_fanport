// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.HardwareLanguageRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Utils;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class HardwareLanguageRequirement : Requirement
    {
        private readonly string _language;

        // PORTED_RVA: 0x4761f58
        public HardwareLanguageRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _language = descrNode.GetString("language", "");
        }

        // PORTED_RVA: 0x476200c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return Localization.DetectDeviceLanguage() == _language;
        }
    }
}
