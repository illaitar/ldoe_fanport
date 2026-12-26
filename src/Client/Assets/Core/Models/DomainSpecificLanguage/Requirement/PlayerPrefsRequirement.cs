// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerPrefsRequirement
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public abstract class PlayerPrefsRequirement : Requirement
    {
        private readonly string _key;

        // PORTED_RVA: 0x477098c
        public string Key => _key;

        // PORTED_RVA: 0x47706ec
        protected PlayerPrefsRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _key = descrNode.GetString("key", "");
        }
    }
}
