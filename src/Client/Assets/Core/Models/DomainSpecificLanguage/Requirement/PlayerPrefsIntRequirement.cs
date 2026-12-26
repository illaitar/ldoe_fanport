// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerPrefsIntRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Utils;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerPrefsIntRequirement : PlayerPrefsRequirement
    {
        private readonly int _value;

        // PORTED_RVA: 0x4770878
        public PlayerPrefsIntRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _value = descrNode.GetInt("value", 0);
        }

        // PORTED_RVA: 0x47708e8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            int current = LdoePlayerPrefs.HasKey(Key) ? LdoePlayerPrefs.GetInt(Key, 0) : 0;
            return _value == current;
        }
    }
}
