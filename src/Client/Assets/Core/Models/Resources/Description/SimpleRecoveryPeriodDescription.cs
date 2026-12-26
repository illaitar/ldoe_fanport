// PORTED_CLASS: Assets.Core.Models.Resources.Description.SimpleRecoveryPeriodDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Resources.Description
{
    public sealed class SimpleRecoveryPeriodDescription : TypedDescription, IRecoveryPeriodDescription
    {
        // PORTED_RVA: 0x5c402bc
        public int Amount { get; }

        // PORTED_RVA: 0x5c402c4
        public SimpleRecoveryPeriodDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Amount = descrNode.GetInt("amount", 0);
        }

        // PORTED_RVA: 0x5c4034c
        public bool TryGetRecoveryInfo(ITsNow now, long lastRecoveryTs, out (int, long) result)
        {
            result = (0, 0L);
            long nowSeconds = (long)now.Now;
            long elapsed = nowSeconds - lastRecoveryTs;
            int count = (int)Math.Max(0L, elapsed / Amount);
            if (count != 0)
            {
                result = (count, nowSeconds + (elapsed / Amount * Amount - elapsed));
            }
            return count != 0;
        }
    }
}
