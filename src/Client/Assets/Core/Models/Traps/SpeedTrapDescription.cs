// PORTED_CLASS: Assets.Core.Models.Traps.SpeedTrapDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Traps
{
    public class SpeedTrapDescription : TrapDescription
    {
        public IAmount SlowSpeed { get; private set; }

        // PORTED_RVA: 0x5b80b50
        public SpeedTrapDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            SlowSpeed = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("slow_speed", (object)0.5f));
        }
    }
}
