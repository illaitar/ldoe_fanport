// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards.FrozenRewardDescription
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards
{
    public sealed class FrozenRewardDescription : Description.Description
    {
        public const string RandomSeedKey = "random_seed";
        private readonly List<FrozenRewardOutcomeDescription> _outcomes;

        // PORTED_RVA: 0x473cad8
        public IFrozenRewardLifetime Lifetime { get; }

        // PORTED_RVA: 0x473cae0
        public bool IsRandom { get; }

        // PORTED_RVA: 0x473cae8
        public IAmount RandomSeed { get; }

        // PORTED_RVA: 0x473caf0
        public IReadOnlyList<FrozenRewardOutcomeDescription> Outcomes => _outcomes;

        // PORTED_RVA: 0x473caf8
        // PORTED_RVA: 0x473d828
        public FrozenRewardDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Lifetime = BuildTypedDescription<IFrozenRewardLifetime>(descrNode.GetNode("lifetime"));
            IsRandom = descrNode.ContainsKey("random_seed");
            RandomSeed = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("random_seed", 0));
            _outcomes = descrNode.BuildList("outcomes", outcomeNode => new FrozenRewardOutcomeDescription(outcomeNode));
        }

        // PORTED_RVA: 0x473ce3c
        public bool TryGetOutcome(string outcomeId, out FrozenRewardOutcomeDescription outcome)
        {
            foreach (FrozenRewardOutcomeDescription item in _outcomes)
            {
                if (item.Id == outcomeId)
                {
                    outcome = item;
                    return true;
                }
            }
            outcome = null;
            return false;
        }

        // PORTED_RVA: 0x473cfc0
        public FrozenRewardOutcomeDescription SelectOutcome(IEntity entity)
        {
            return IsRandom ? GetRandomOutcome(entity) : GetFirstMatchingOutcome(entity);
        }

        // PORTED_RVA: 0x473cfd0
        private FrozenRewardOutcomeDescription GetFirstMatchingOutcome(IEntity entity)
        {
            for (int i = 0; i < _outcomes.Count - 1; i++)
            {
                if (_outcomes[i].Requirement.Check(entity, entity.Context.Arguments))
                {
                    return _outcomes[i];
                }
            }
            return _outcomes[_outcomes.Count - 1];
        }

        // PORTED_RVA: 0x473d184
        private FrozenRewardOutcomeDescription GetRandomOutcome(IEntity entity)
        {
            IArguments arguments = entity.Context.Arguments;
            using (PooledList<FrozenRewardOutcomeDescription> outcomes = PooledList<FrozenRewardOutcomeDescription>.Get())
            using (PooledList<double> weights = PooledList<double>.Get())
            {
                double totalWeight = 0.0;
                for (int i = 0; i < _outcomes.Count - 1; i++)
                {
                    FrozenRewardOutcomeDescription outcome = _outcomes[i];
                    if (outcome.Requirement.Check(entity, arguments))
                    {
                        double weight = outcome.Weight.Generate(entity, arguments);
                        outcomes.Add(outcome);
                        weights.Add(weight);
                        totalWeight += weight;
                    }
                }
                if (outcomes.List.Count == 0)
                {
                    return _outcomes[_outcomes.Count - 1];
                }
                float unit = SeedHash.Unit(entity.Context.Player.Uid, Id, (int)RandomSeed.Generate(entity, arguments));
                double acc = 0.0;
                for (int i = 0; i < outcomes.List.Count - 1; i++)
                {
                    acc += weights.List[i];
                    if (unit <= acc / totalWeight)
                    {
                        return outcomes.List[i];
                    }
                }
                return outcomes.List[outcomes.List.Count - 1];
            }
        }
    }
}
