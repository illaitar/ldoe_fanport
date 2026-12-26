// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.RegionalEndOfCycleRemainingTimeAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.RegionalEncounters;
using Assets.Core.Models.Users.LocalTimers;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class RegionalEndOfCycleRemainingTimeAmount : Amount
    {
        private readonly string _regionalModelId;

        // PORTED_RVA: 0x47e4628
        public RegionalEndOfCycleRemainingTimeAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _regionalModelId = descrNode.GetString("model", string.Empty);
        }

        // PORTED_RVA: 0x47e46b8
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            ILocalTimer timer = entity.Context.Player.EventModelStorage.GetModel<RegionalEncountersModel>(_regionalModelId).EndOfCycleTimer;
            return timer == null ? 0.0 : timer.RemainingTime.TotalSeconds;
        }
    }
}
