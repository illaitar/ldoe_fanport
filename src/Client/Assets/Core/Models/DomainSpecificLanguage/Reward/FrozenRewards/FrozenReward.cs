// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards.FrozenReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards
{
    public sealed class FrozenReward : Reward
    {
        // PORTED_RVA: 0x473c530
        public string Id { get; }

        // PORTED_RVA: 0x473c538
        public FrozenReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Id = descrNode.GetString("id", "");
        }

        // PORTED_RVA: 0x473c5c8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return FreezeOutcome(entity).Reward.Award(entity, arguments);
        }

        // PORTED_RVA: 0x473c790
        protected override IAwaiter<IRewardResult> OnAwardAsync(IEntity entity, IArguments arguments = null)
        {
            return FreezeOutcome(entity).Reward.AwardAsync(entity, arguments);
        }

        // PORTED_RVA: 0x473c85c
        public FrozenRewardOutcomeDescription GetOutcome(IPlayer player)
        {
            return player.FrozenRewardsStorage.GetOutcome(player.References.FrozenRewards[Id]);
        }

        // PORTED_RVA: 0x473c9a0
        public IReadOnlyList<FrozenRewardOutcomeDescription> GetPossibleOutcomes(References references)
        {
            return references.FrozenRewards[Id].Outcomes;
        }

        // PORTED_RVA: 0x473c694
        private FrozenRewardOutcomeDescription FreezeOutcome(IEntity entity)
        {
            Player player = entity.Context.Player;
            return player.FrozenRewardsStorage.FreezeOutcome(player.References.FrozenRewards[Id]);
        }

        // PORTED_RVA: 0x473ca08
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            bool exists = references.FrozenRewards.ContainsKey(Id);
            if (!exists)
            {
                logFunc(this, "Frozen reward '" + Id + "' doesn't exist");
            }
            return exists;
        }
    }
}
