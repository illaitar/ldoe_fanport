// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.ReplaceableEndOfCycleLocalTimerDurationDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class ReplaceableEndOfCycleLocalTimerDurationDescription : TypedDescription, IEndOfCycleLocalTimerDurationDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5e03bd8
        public int Amount { get; }

        // PORTED_RVA: 0x5e03be0
        public int? AfterBossKillAmount { get; }

        // PORTED_RVA: 0x5e03be8
        public string BodyTerm { get; }

        // PORTED_RVA: 0x5e03bf0
        public string AfterBossKillBodyTerm { get; }

        // PORTED_RVA: 0x5e03bf8
        public string CompletionTerm { get; }

        // PORTED_RVA: 0x5e03c00
        public ReplaceableEndOfCycleLocalTimerDurationDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Amount = descrNode.GetInt("amount");
            AfterBossKillAmount = descrNode.GetInt("after_boss_kill_amount");
            BodyTerm = descrNode.GetString("body_term", string.Empty);
            AfterBossKillBodyTerm = descrNode.GetString("after_boss_kill_body_term", BodyTerm);
            CompletionTerm = descrNode.GetString("completion_term", string.Empty);
        }
    }
}
