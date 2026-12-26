// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerPrefsFloatRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Utils;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerPrefsFloatRequirement : PlayerPrefsRequirement
    {
        private readonly float _value;

        // PORTED_RVA: 0x477067c
        public PlayerPrefsFloatRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _value = descrNode.GetFloat("value", 0f);
        }

        // PORTED_RVA: 0x477079c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            float current = LdoePlayerPrefs.HasKey(Key) ? LdoePlayerPrefs.GetFloat(Key, 0f) : 0f;
            return Math.Abs(_value - current) < 0.001;
        }
    }
}
