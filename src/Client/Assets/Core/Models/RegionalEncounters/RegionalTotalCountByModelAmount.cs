// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalTotalCountByModelAmount
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalTotalCountByModelAmount : DomainSpecificLanguage.Amount.Amount
    {
        private enum Selector
        {
            CompletedEncounters = 0,
            BossKills = 1,
        }

        private readonly Selector _selector;

        // PORTED_RVA: 0x5e19890
        public string Model { get; }

        // PORTED_RVA: 0x5e19898
        public RegionalTotalCountByModelAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Model = descrNode.GetString("model", string.Empty);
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

        // PORTED_RVA: 0x5e199f0
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            RegionalEncountersModel model = entity.Context.Player.EventModelStorage.GetModel<RegionalEncountersModel>(Model);
            return _selector switch
            {
                Selector.CompletedEncounters => model.TotalCompletedEncountersCount,
                Selector.BossKills => model.TotalBossKillsCount,
                _ => throw new ArgumentOutOfRangeException(),
            };
        }
    }
}
