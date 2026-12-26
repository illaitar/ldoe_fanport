// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PlayerPrefsFloatAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Utils;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PlayerPrefsFloatAmount : Amount
    {
        private readonly string _key;

        // PORTED_RVA: 0x47e0e4c
        public PlayerPrefsFloatAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _key = descrNode.GetString("key", string.Empty);
        }

        // PORTED_RVA: 0x47e0edc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return LdoePlayerPrefs.HasKey(_key) ? LdoePlayerPrefs.GetFloat(_key) : 0.0;
        }
    }
}
