// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PlayerPrefsIntReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;
using Utils;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PlayerPrefsIntReward : Reward
    {
        private readonly string _key;
        private readonly int _value;

        // PORTED_RVA: 0x470abdc
        public PlayerPrefsIntReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _key = descrNode.GetString("key", "");
            _value = descrNode.GetInt("value", 0);
        }

        // PORTED_RVA: 0x470aca0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LdoePlayerPrefs.SetInt(_key, _value);
            return EmptyRewardResult.Instance;
        }
    }
}
