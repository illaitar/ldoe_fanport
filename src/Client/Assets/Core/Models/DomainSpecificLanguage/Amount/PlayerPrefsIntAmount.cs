// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PlayerPrefsIntAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Utils;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PlayerPrefsIntAmount : Amount
    {
        private readonly string _key;

        // PORTED_RVA: 0x47e0f6c
        public PlayerPrefsIntAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _key = descrNode.GetString("key", string.Empty);
        }

        // PORTED_RVA: 0x47e0ffc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return LdoePlayerPrefs.HasKey(_key) ? LdoePlayerPrefs.GetInt(_key) : 0;
        }
    }
}
