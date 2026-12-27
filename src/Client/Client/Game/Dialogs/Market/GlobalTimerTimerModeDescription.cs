// PORTED_CLASS: Client.Game.Dialogs.Market.GlobalTimerTimerModeDescription
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;
using Models.Model.GlobalTimers;

namespace Client.Game.Dialogs.Market
{
    public sealed class GlobalTimerTimerModeDescription : TypedDescription, ITimerModeDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly string _globalTimerId;

        // PORTED_RVA: 0x512a728
        public bool Renewable => GlobalTimer.Renewable;

        // PORTED_RVA: 0x512a7d0
        private IGlobalTimer GlobalTimer => GameManager.Instance.EntityContext.GlobalTimersModelView.GlobalTimers[_globalTimerId];

        // PORTED_RVA: 0x512a68c
        public GlobalTimerTimerModeDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _globalTimerId = descrNode.GetString("global_timer_id", string.Empty);
        }

        // PORTED_RVA: 0x512a968
        public TimeSpan GetRemainingTime(Player player, long lastResetTs)
        {
            return GlobalTimer.GetActivityInfo().Item2;
        }

        // PORTED_RVA: 0x512aa1c
        public bool IsExpired(Player player, long lastResetTs)
        {
            return GlobalTimer.GetCompletionInfo(TimeSpan.FromSeconds(lastResetTs)).Item1;
        }
    }
}
