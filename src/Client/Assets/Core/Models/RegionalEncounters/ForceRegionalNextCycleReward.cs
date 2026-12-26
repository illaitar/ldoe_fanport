// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.ForceRegionalNextCycleReward
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class ForceRegionalNextCycleReward : DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _model;

        // PORTED_RVA: 0x5e1e9b0
        public ForceRegionalNextCycleReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _model = descrNode.GetString("model", string.Empty);
        }

        // PORTED_RVA: 0x5e1ea40
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            entity.Context.Player.EventModelStorage.GetModel<RegionalEncountersModel>(_model).ForceNextCycle();
            return new EmptyRewardResult(Type);
        }
    }
}
