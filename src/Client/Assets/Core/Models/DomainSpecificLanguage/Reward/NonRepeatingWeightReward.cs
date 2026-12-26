// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.NonRepeatingWeightReward
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Assets.Core.Models.EntitiesFinders;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine.Pool;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class NonRepeatingWeightReward : Reward, IRandomReward
    {
        private const int MaxRewardsLimit = 52;
        private readonly string _maskResource;
        private readonly IReward _defaultReward;
        private readonly string _randomId;
        private readonly Dictionary<IWeightReward, int> _rewards;
        private readonly IEntitiesFinder _rewardsReceiverEntitiesFinder;
        private readonly IEntitiesFinder _resourceCheckEntitiesFinder;

        // PORTED_RVA: 0x4705fe0
        public NonRepeatingWeightReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            int index = 0;
            _rewards = descrNode.GetNodeList("rewards").ToDictionary(
                node => (IWeightReward)new WeightReward.WeightReward(node),
                _ => index++);
            _maskResource = descrNode.GetString("mask_resource", "");
            _randomId = descrNode.GetString("random", "weight_reward");
            _defaultReward = BuildTypedDescription<IReward>(descrNode.GetNode("default_reward"));
            _rewardsReceiverEntitiesFinder = BuildTypedDescription<IEntitiesFinder>(descrNode.GetNode("rewards_receiver_entities_finder"));
            _resourceCheckEntitiesFinder = BuildTypedDescription<IEntitiesFinder>(descrNode.GetNode("resource_check_entities_finder"));
        }

        // PORTED_RVA: 0x4706354
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IEntity resourceCheckEntity = _resourceCheckEntitiesFinder.GetEntities(entity, arguments).First();
            IEntity receiverEntity = _rewardsReceiverEntitiesFinder.GetEntities(entity, arguments).First();
            IWeightReward weightReward = CalculateRandomReward<IWeightReward>(entity, arguments);
            IReward reward;
            if (weightReward == null)
            {
                reward = _defaultReward;
            }
            else
            {
                IResource maskResource = resourceCheckEntity.Get<IResourceCollection>("resources")[_maskResource];
                long mask = (long)maskResource.GetAmount();
                maskResource.SetAmount(mask | (1L << _rewards[weightReward]));
                reward = weightReward.Reward;
            }

            reward.Award(receiverEntity, arguments);
            List<SingleRewardInfo> rewardData = reward.GetInfo().ToList();
            return new EmptyRewardResult(Type, null, null, rewardData);
        }

        // PORTED_RVA: 0x67521b4
        public T CalculateRandomReward<T>(IEntity entity, IArguments arguments = null) where T : class
        {
            if (arguments == null)
            {
                arguments = new Arguments.Arguments();
            }

            if (!arguments.ContainsKey("random"))
            {
                arguments.Set("random", _randomId);
            }

            IEntity resourceCheckEntity = _resourceCheckEntitiesFinder.GetEntities(entity, arguments).First();
            IEntity receiverEntity = _rewardsReceiverEntitiesFinder.GetEntities(entity, arguments).First();
            long mask = (long)resourceCheckEntity.Get<IResourceCollection>("resources")[_maskResource].GetAmount();

            using (CollectionPool<List<IWeightReward>, IWeightReward>.Get(out List<IWeightReward> list))
            {
                double totalWeight = 0.0;
                foreach (IWeightReward weightReward in _rewards.Keys)
                {
                    if (((mask >> _rewards[weightReward]) & 1L) == 0 && weightReward.Requirement.Check(receiverEntity, arguments))
                    {
                        list.Add(weightReward);
                        totalWeight += weightReward.Weight.Generate(receiverEntity, arguments);
                    }
                }

                if (list.Count != 0)
                {
                    float roll = receiverEntity.Context.Player.Get<RandomModels>("randoms")[_randomId].FromRange(0f, 1f);
                    double acc = 0.0;
                    for (int i = 0; i < list.Count; i++)
                    {
                        IWeightReward weightReward = list[i];
                        acc += weightReward.Weight.Generate(receiverEntity, arguments);
                        if (roll <= acc / totalWeight || i == list.Count - 1)
                        {
                            return (T)weightReward;
                        }
                    }
                }
            }

            return null;
        }
    }
}
