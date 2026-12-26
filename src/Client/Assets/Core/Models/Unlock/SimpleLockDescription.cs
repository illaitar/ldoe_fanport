// PORTED_CLASS: Assets.Core.Models.Unlock.SimpleLockDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Extensions;

namespace Assets.Core.Models.Unlock
{
    public class SimpleLockDescription : LockDescriptionBase
    {
        // PORTED_RVA: 0x5b7df60
        public IAmount UnlockDuration { get; }

        // PORTED_RVA: 0x5b7df68
        public string UnlockStartTriggerId { get; }

        // PORTED_RVA: 0x5b7df70
        public string UnlockEndTriggerId { get; }

        // PORTED_RVA: 0x5b7df78
        public IPrice UnlockPrice { get; }

        // PORTED_RVA: 0x5b7df80
        public SimpleLockDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            UnlockDuration = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("unlock_duration", 0));
            UnlockStartTriggerId = descrNode.GetString("unlock_start_trigger_id");
            UnlockEndTriggerId = descrNode.GetString("unlock_end_trigger_id");
            UnlockPrice = BuildTypedDescription<IPrice>(descrNode.TryGetNode("unlock_price"));
            _ = UnlockPrice.IsAsync;
        }
    }
}
