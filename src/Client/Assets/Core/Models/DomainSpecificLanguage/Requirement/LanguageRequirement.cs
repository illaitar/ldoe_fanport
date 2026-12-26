// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.LanguageRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class LanguageRequirement : Requirement
    {
        private readonly string _languageCode;

        // PORTED_RVA: 0x4767b28
        public LanguageRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _languageCode = descrNode.GetString("language_code", "");
        }

        // PORTED_RVA: 0x4767bd8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return LocalizationManager.CurrentLanguageCode == _languageCode;
        }
    }
}
