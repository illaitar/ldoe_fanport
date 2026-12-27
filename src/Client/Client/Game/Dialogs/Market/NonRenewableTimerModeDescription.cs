// PORTED_CLASS: Client.Game.Dialogs.Market.NonRenewableTimerModeDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;

namespace Client.Game.Dialogs.Market
{
    public sealed class NonRenewableTimerModeDescription : TypedDescription, ITimerModeDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IAmount _endTs;

        // PORTED_RVA: 0x512ab18
        public bool Renewable => false;

        // PORTED_RVA: 0x512ab20
        public NonRenewableTimerModeDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _endTs = BuildTypedDescription<IAmount>(descrNode.GetValue<object>("end_ts"), 0);
        }

        // PORTED_RVA: 0x512aca4
        public TimeSpan GetRemainingTime(Player player, long lastResetTs)
        {
            long endTs = (long)_endTs.Generate(player);
            long now = (long)player.TsNow.Now;
            return TimeSpan.FromSeconds(Math.Max(endTs - now, 0L));
        }

        // PORTED_RVA: 0x512ae68
        public bool IsExpired(Player player, long lastResetTs)
        {
            return GetRemainingTime(player, lastResetTs).TotalSeconds == 0.0;
        }
    }
}
