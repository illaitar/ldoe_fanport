// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.SimpleEndOfCycleLocalTimerDurationDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class SimpleEndOfCycleLocalTimerDurationDescription : TypedDescription, IEndOfCycleLocalTimerDurationDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5e03e10
        public int Amount { get; }

        public int? AfterBossKillAmount
        {
            // PORTED_RVA: 0x5e03e18
            get => null;
        }

        // PORTED_RVA: 0x5e03e20
        public string BodyTerm { get; }

        public string AfterBossKillBodyTerm
        {
            // PORTED_RVA: 0x5e03e28
            get => BodyTerm;
        }

        // PORTED_RVA: 0x5e03e30
        public string CompletionTerm { get; }

        // PORTED_RVA: 0x5e03e38
        public SimpleEndOfCycleLocalTimerDurationDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Amount = descrNode.GetInt("amount");
            BodyTerm = descrNode.GetString("body_term", string.Empty);
            CompletionTerm = descrNode.GetString("completion_term", string.Empty);
        }
    }
}
