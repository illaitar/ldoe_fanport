// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PlayerPrefsFloatReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;
using Utils;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PlayerPrefsFloatReward : Reward
    {
        private readonly string _key;
        private readonly float _value;

        // PORTED_RVA: 0x470aa78
        public PlayerPrefsFloatReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _key = descrNode.GetString("key", "");
            _value = descrNode.GetFloat("value", 0f);
        }

        // PORTED_RVA: 0x470ab3c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LdoePlayerPrefs.SetFloat(_key, _value);
            return EmptyRewardResult.Instance;
        }
    }
}
