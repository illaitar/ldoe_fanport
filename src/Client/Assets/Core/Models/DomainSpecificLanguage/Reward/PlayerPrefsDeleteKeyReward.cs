// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PlayerPrefsDeleteKeyReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;
using Utils;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PlayerPrefsDeleteKeyReward : Reward
    {
        private readonly string _key;

        // PORTED_RVA: 0x470a95c
        public PlayerPrefsDeleteKeyReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _key = descrNode.GetString("key", "");
        }

        // PORTED_RVA: 0x470a9e8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LdoePlayerPrefs.DeleteKey(_key);
            return EmptyRewardResult.Instance;
        }
    }
}
