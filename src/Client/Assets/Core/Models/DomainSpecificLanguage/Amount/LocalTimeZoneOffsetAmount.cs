// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LocalTimeZoneOffsetAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class LocalTimeZoneOffsetAmount : Amount
    {
        // PORTED_RVA: 0x47d75cc
        public LocalTimeZoneOffsetAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47d75d4
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return TimeZoneInfo.Local.GetUtcOffset(entity.Context.TsNow.ToUtcDateTime()).TotalSeconds;
        }
    }
}
