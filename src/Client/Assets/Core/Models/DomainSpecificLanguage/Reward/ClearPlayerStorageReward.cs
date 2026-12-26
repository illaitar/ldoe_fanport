// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ClearPlayerStorageReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ClearPlayerStorageReward : Reward
    {
        private readonly string _storage;

        // PORTED_RVA: 0x46dae68
        public ClearPlayerStorageReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _storage = descrNode.GetString("storage", "");
        }

        // PORTED_RVA: 0x46daef8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            PlayerStorageModel model = entity.Get<PlayerStorageModels>("player_storages").GetModel(_storage);
            if (model != null)
            {
                model.PropertiesNode.Clear();
            }
            return new EmptyRewardResult(Type);
        }
    }
}
