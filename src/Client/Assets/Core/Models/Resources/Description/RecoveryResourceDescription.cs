// PORTED_CLASS: Assets.Core.Models.Resources.Description.RecoveryResourceDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Resources.Description
{
    public class RecoveryResourceDescription : ResourceDescription
    {
        // PORTED_RVA: 0x5c40138
        public DoublePrivate MaxAmount { get; }

        // PORTED_RVA: 0x5c40140
        public DoublePrivate AddAmount { get; }

        // PORTED_RVA: 0x5c40148
        public IRecoveryPeriodDescription RecoveryPeriod { get; }

        // PORTED_RVA: 0x5c40150
        public RecoveryResourceDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MaxAmount = new DoublePrivate(descrNode.GetDouble("max_amount", 0.0));
            AddAmount = new DoublePrivate(descrNode.GetDouble("add_amount", 1.0));
            RecoveryPeriod = BuildTypedDescription<IRecoveryPeriodDescription>(descrNode.GetNode("recovery_period"));
        }
    }
}
