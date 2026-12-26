// PORTED_CLASS: Assets.Core.Models.GlobalTimers.ReferenceGlobalTimerDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;
using Models.Model.GlobalTimers;

namespace Assets.Core.Models.GlobalTimers
{
    public sealed class ReferenceGlobalTimerDescription : TypedDescription, IGlobalTimerDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5dc4dd4
        public string GlobalTimerId { get; }

        // PORTED_RVA: 0x5dc4ddc
        public ReferenceGlobalTimerDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            GlobalTimerId = descrNode.GetString("global_timer_id", "");
        }

        // PORTED_RVA: 0x5dc4e7c
        public IGlobalTimer CreateGlobalTimer(string id, IEntityContext context)
        {
            return context.References.GlobalTimers[GlobalTimerId].CreateGlobalTimer(id, context);
        }
    }
}
