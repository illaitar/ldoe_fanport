// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalTotalCountAmount
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalTotalCountAmount : DomainSpecificLanguage.Amount.Amount
    {
        private enum Selector
        {
            CompletedEncounters = 0,
            BossKills = 1,
        }

        private readonly Selector _selector;

        // PORTED_RVA: 0x5e190c8
        public RegionalTotalCountAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            string selector = descrNode.GetString("selector", "completed_encounters");
            switch (selector)
            {
                case "completed_encounters":
                    _selector = Selector.CompletedEncounters;
                    break;
                case "boss_kills":
                    _selector = Selector.BossKills;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        // PORTED_RVA: 0x5e191cc
        // PORTED_RVA: 0x5e1949c
        // PORTED_RVA: 0x5e194b4
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            IReadOnlyCollection<RegionalEncountersModel> availableModels = entity.Context.Player.RegionalEncountersModelProvider.AvailableModels;
            return _selector switch
            {
                Selector.CompletedEncounters => availableModels.Sum(model => model.TotalCompletedEncountersCount),
                Selector.BossKills => availableModels.Sum(model => model.TotalBossKillsCount),
                _ => throw new ArgumentOutOfRangeException(),
            };
        }
    }
}
