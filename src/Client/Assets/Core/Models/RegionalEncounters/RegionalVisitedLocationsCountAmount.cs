// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalVisitedLocationsCountAmount
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalVisitedLocationsCountAmount : DomainSpecificLanguage.Amount.Amount
    {
        private enum Selector
        {
            Visited = 0,
            Despawned = 1,
            DespawnedCompleted = 2,
            DespawnedExpired = 3,
        }

        private readonly Selector _selector;

        // PORTED_RVA: 0x5e19eb8
        public string Model { get; }

        // PORTED_RVA: 0x5e19ec0
        public RegionalVisitedLocationsCountAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Model = descrNode.GetString("model", string.Empty);
            _selector = descrNode.GetEnum<Selector>("selector")
                .AssertIsTrue("Parameter 'selector' must be one of 'visited', 'despawned', 'despawned_completed', 'despawned_expired'");
        }

        // PORTED_RVA: 0x5e19fd8
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            RegionalEncountersModel model = entity.Context.Player.EventModelStorage.GetModel<RegionalEncountersModel>(Model);
            if (Platform.CurrentEnvironment == Platform.Environment.Editor)
            {
                _ = model.Description.EncountersStage.HasEncounterLifetime;
            }

            ValueTuple<int, int> despawnedCount = model.DespawnedVisitedLocationsCount;
            switch (_selector)
            {
                case Selector.Visited:
                    return model.VisitedLocationsCount;
                case Selector.Despawned:
                    return despawnedCount.Item1 + despawnedCount.Item2;
                case Selector.DespawnedCompleted:
                    return despawnedCount.Item1;
                case Selector.DespawnedExpired:
                    return despawnedCount.Item2;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
