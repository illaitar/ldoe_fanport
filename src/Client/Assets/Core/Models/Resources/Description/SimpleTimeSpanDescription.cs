// PORTED_CLASS: Assets.Core.Models.Resources.Description.SimpleTimeSpanDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Resources.Description
{
    public sealed class SimpleTimeSpanDescription : TypedDescription, ITimeSpanDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IAmount _beginTs;
        private readonly IAmount _period;

        // PORTED_RVA: 0x5c3f4b8
        public SimpleTimeSpanDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _beginTs = BuildTypedDescription<IAmount>(descrNode.GetValue("begin_ts", (object)0));
            _period = BuildTypedDescription<IAmount>(descrNode.GetValue("period", (object)0));
        }

        // PORTED_RVA: 0x5c3f698
        public TimeSpan GetBeginTs(EntityContext context)
        {
            return TimeSpan.FromSeconds(_beginTs.Generate(context.Player, context.Arguments));
        }

        // PORTED_RVA: 0x5c3f7ac
        public TimeSpan GetPeriod(EntityContext context)
        {
            return TimeSpan.FromSeconds(_period.Generate(context.Player, context.Arguments));
        }
    }
}
