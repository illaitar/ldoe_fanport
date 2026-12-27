// PORTED_CLASS: Client.Game.Dialogs.Market.RenewableTimerModeDescription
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
    public sealed class RenewableTimerModeDescription : TypedDescription, ITimerModeDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IAmount _duration;

        // PORTED_RVA: 0x512aef0
        public bool Renewable => true;

        // PORTED_RVA: 0x512aef8
        public RenewableTimerModeDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _duration = BuildTypedDescription<IAmount>(descrNode.GetValue("duration", (object)0));
        }

        // PORTED_RVA: 0x512b034
        public TimeSpan GetRemainingTime(Player player, long lastResetTs)
        {
            long duration = (long)_duration.Generate(player);
            long now = (long)player.TsNow.Now;
            return TimeSpan.FromSeconds(Math.Max(duration + lastResetTs - now, 0L));
        }

        // PORTED_RVA: 0x512b208
        public bool IsExpired(Player player, long lastResetTs)
        {
            return GetRemainingTime(player, lastResetTs).TotalSeconds == 0.0;
        }
    }
}
