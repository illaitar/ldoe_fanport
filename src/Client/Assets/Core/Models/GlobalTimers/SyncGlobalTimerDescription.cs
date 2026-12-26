// PORTED_CLASS: Assets.Core.Models.GlobalTimers.SyncGlobalTimerDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.GlobalTimers
{
    public sealed class SyncGlobalTimerDescription : TypedDescription, IGlobalTimerDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5dc5304
        public string SyncGlobalTimerId { get; }

        // PORTED_RVA: 0x5dc530c
        public SyncGlobalTimerDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            SyncGlobalTimerId = descrNode.GetString("sync_global_timer_id", "");
        }

        // PORTED_RVA: 0x5dc53ac
        public IGlobalTimer CreateGlobalTimer(string id, IEntityContext context)
        {
            global::Models.Model.GlobalTimers.IGlobalTimerDescription timerDescription = context.SyncContext.SyncGameManager.Models.UserModel.GlobalTimers.Get<global::Models.Model.GlobalTimers.IGlobalTimerDescription>(SyncGlobalTimerId);
            SyncGlobalTimerNow now = new SyncGlobalTimerNow(context.SyncContext.SyncGameManager.UserEntityContext.Timers);
            return timerDescription.CreateTimer(id, now);
        }
    }
}
