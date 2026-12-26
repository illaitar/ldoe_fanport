// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards.FrozenRewardFirst
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards
{
    public sealed class FrozenRewardFirst : Reward
    {
        private readonly List<FrozenRewardFirstOption> _options;

        // PORTED_RVA: 0x473d884
        public IReadOnlyList<FrozenRewardFirstOption> Options => _options;

        // PORTED_RVA: 0x473d88c
        // PORTED_RVA: 0x473e468
        public FrozenRewardFirst(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _options = descrNode.BuildList("options", optionNode => new FrozenRewardFirstOption(optionNode));
        }

        // PORTED_RVA: 0x473d9d4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return FreezeOutcome(entity).Reward.Award(entity, arguments);
        }

        // PORTED_RVA: 0x473db74
        protected override IAwaiter<IRewardResult> OnAwardAsync(IEntity entity, IArguments arguments = null)
        {
            return FreezeOutcome(entity).Reward.AwardAsync(entity, arguments);
        }

        // PORTED_RVA: 0x473dc40
        public FrozenRewardOutcomeDescription GetOutcome(IPlayer player)
        {
            return player.FrozenRewardsStorage.GetOutcome(GetSelectedDescription(player));
        }

        // PORTED_RVA: 0x473df28
        // PORTED_RVA: 0x473e638
        public IEnumerable<FrozenRewardOutcomeDescription> GetPossibleOutcomes(References references)
        {
            foreach (FrozenRewardFirstOption option in _options)
            {
                FrozenRewardDescription description = references.FrozenRewards[option.Id];
                foreach (FrozenRewardOutcomeDescription outcome in description.Outcomes)
                {
                    if (option.Matches(outcome))
                    {
                        yield return outcome;
                    }
                }
            }
        }

        // PORTED_RVA: 0x473daa0
        private FrozenRewardOutcomeDescription FreezeOutcome(IEntity entity)
        {
            Player player = entity.Context.Player;
            return player.FrozenRewardsStorage.FreezeOutcome(GetSelectedDescription(player));
        }

        // PORTED_RVA: 0x473dd08
        private FrozenRewardDescription GetSelectedDescription(IPlayer player)
        {
            Descriptions<FrozenRewardDescription> frozenRewards = player.References.FrozenRewards;
            for (int i = 0; i < _options.Count - 1; i++)
            {
                FrozenRewardDescription description = frozenRewards[_options[i].Id];
                if (_options[i].Matches(player.FrozenRewardsStorage.GetOutcome(description)))
                {
                    return description;
                }
            }
            return frozenRewards[_options[_options.Count - 1].Id];
        }

        // PORTED_RVA: 0x473e048
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (_options.Count == 0)
            {
                logFunc(this, "'options' field is empty");
                return false;
            }
            bool isValid = true;
            for (int i = 0; i < _options.Count; i++)
            {
                FrozenRewardFirstOption option = _options[i];
                bool noOutcome = string.IsNullOrEmpty(option.Outcome);
                int lastIndex = _options.Count - 1;
                if (i == lastIndex && !noOutcome)
                {
                    logFunc(this, "Last option '" + option.Id + "' must have no outcome");
                    isValid = false;
                }
                if (i != lastIndex && noOutcome)
                {
                    logFunc(this, "Option '" + option.Id + "' without outcome must be the last");
                    isValid = false;
                }
                if (!references.FrozenRewards.TryGetValue(option.Id, out FrozenRewardDescription description))
                {
                    logFunc(this, "Frozen reward '" + option.Id + "' doesn't exist");
                    isValid = false;
                }
                else if (!noOutcome && !description.TryGetOutcome(option.Outcome, out _))
                {
                    logFunc(this, "Frozen reward '" + option.Id + "' has no outcome '" + option.Outcome + "'");
                    isValid = false;
                }
            }
            return isValid;
        }
    }
}
