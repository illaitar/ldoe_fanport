// PORTED_CLASS: Assets.Core.Models.Users.FrozenRewards.FrozenRewardsStorage
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards;

namespace Assets.Core.Models.Users.FrozenRewards
{
    public sealed class FrozenRewardsStorage : PlayerStorageContainer<FrozenRewardState>
    {
        private readonly Player _player;
        private readonly Descriptions<FrozenRewardDescription> _frozenRewards;

        // PORTED_RVA: 0x6088688
        public FrozenRewardsStorage(PlayerStorageModels storage, Player player, Descriptions<FrozenRewardDescription> frozenRewards)
            : base(storage.GetModel("frozen_rewards"))
        {
            _player = player;
            _frozenRewards = frozenRewards;
        }

        // PORTED_RVA: 0x6088734
        protected override void OnInit()
        {
            using (Repository.Values.ToListFromPool(out List<FrozenRewardState> list))
            {
                foreach (FrozenRewardState state in list)
                {
                    if (!_frozenRewards.TryGetValue(state.Id, out FrozenRewardDescription description) ||
                        !description.TryGetOutcome(state.Outcome, out _))
                    {
                        RemoveItem(state.Id, out _);
                    }
                }
            }
        }

        // PORTED_RVA: 0x6088a4c
        public bool TryGetFrozenOutcome(FrozenRewardDescription description, out FrozenRewardOutcomeDescription outcome)
        {
            if (description.Lifetime.TryGetMark(_player, out long mark))
            {
                return TryGetFrozenOutcome(description, mark, out outcome);
            }
            outcome = null;
            return false;
        }

        // PORTED_RVA: 0x6088c7c
        public FrozenRewardOutcomeDescription GetOutcome(FrozenRewardDescription description)
        {
            if (!TryGetFrozenOutcome(description, out FrozenRewardOutcomeDescription outcome))
            {
                outcome = description.SelectOutcome(_player);
            }
            return outcome;
        }

        // PORTED_RVA: 0x6088cc8
        public FrozenRewardOutcomeDescription FreezeOutcome(FrozenRewardDescription description)
        {
            if (!description.Lifetime.TryGetMark(_player, out long mark))
            {
                return description.SelectOutcome(_player);
            }
            if (!TryGetFrozenOutcome(description, mark, out FrozenRewardOutcomeDescription outcome))
            {
                outcome = description.SelectOutcome(_player);
                GetOrCreateItem(description.Id).Freeze(outcome.Id, mark);
            }
            return outcome;
        }

        // PORTED_RVA: 0x6088e20
        public bool TryGetState(string id, out FrozenRewardState state)
        {
            return Repository.TryGetValue(id, out state);
        }

        // PORTED_RVA: 0x6088ee8
        public void Unfreeze(string id)
        {
            RemoveItem(id, out _);
        }

        // PORTED_RVA: 0x6088b50
        private bool TryGetFrozenOutcome(FrozenRewardDescription description, long lifetimeMark, out FrozenRewardOutcomeDescription outcome)
        {
            if (Repository.TryGetValue(description.Id, out FrozenRewardState state) && state.LifetimeMark == lifetimeMark)
            {
                return description.TryGetOutcome(state.Outcome, out outcome);
            }
            outcome = null;
            return false;
        }

        // PORTED_RVA: 0x6088f4c
        protected override FrozenRewardState CreateItem(string id, IDictionary<string, object> initNode)
        {
            return new FrozenRewardState(id, initNode);
        }
    }
}
