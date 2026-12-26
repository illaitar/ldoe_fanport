// PORTED_CLASS: LocalPackages.Producer.Tasks.RewardTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class RewardTask : ProducerTask<RewardTaskDescription>
    {
        // PORTED_RVA: 0x47adc9c
        private static readonly Func<object, IList<IReward>> BuildRewards = raw =>
        {
            var list = new List<IReward>();
            if (!(raw is IEnumerable enumerable) || raw is string)
            {
                return list;
            }

            foreach (object item in enumerable)
            {
                if (item is IDictionary<string, object> dict)
                {
                    string type = dict.GetString("type", string.Empty);
                    if (!string.IsNullOrWhiteSpace(type))
                    {
                        IReward reward = FactoryManager.Factory.Build<IReward>(type, new object[] { dict });
                        if (reward != null)
                        {
                            list.Add(reward);
                        }
                    }
                }
            }

            return list;
        };

        private BoundDataInstanceCache<IList<IReward>> _rewardsCache;

        // PORTED_RVA: 0x47acf74
        public override bool IsInstant => true;

        // PORTED_RVA: 0x47acf14
        public RewardTask(RewardTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x47acf7c
        protected override void OnStart()
        {
            IList<IReward> rewards = GetBoundDataInstance("rewards", Description.RewardsRaw, ref _rewardsCache, BuildRewards, Description.Rewards);
            if (Description.Target == RewardTarget.Tracked)
            {
                AwardToTracked(rewards);
            }
            else
            {
                AwardToPlayer(rewards);
            }

            Complete();
        }

        // PORTED_RVA: 0x47ad784
        private void AwardToPlayer(IList<IReward> rewards)
        {
            IEntity entity = Context.Entity;
            if (entity == null)
            {
                entity = Context.EntityContext?.Player;
                if (entity == null)
                {
                    return;
                }
            }

            for (int i = 0; i < rewards.Count; i++)
            {
                rewards[i].Award(entity, Context.Arguments);
            }
        }

        // PORTED_RVA: 0x47ad0a4
        private void AwardToTracked(IList<IReward> rewards)
        {
            string key = Description.TrackingKey.Read(Values);
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            LocationModel location = Context.Location;
            if (location == null)
            {
                return;
            }

            HashSet<string> ids = Context.EntityTracker?.GetAll(key);
            if (ids == null || ids.Count == 0)
            {
                return;
            }

            foreach (string uid in ids)
            {
                CharacterModel item = location.Characters.GetItem(uid);
                if (item != null && !item.IsDead)
                {
                    foreach (IReward reward in rewards)
                    {
                        reward.Award(item, Context.Arguments);
                    }
                }
            }
        }
    }
}
