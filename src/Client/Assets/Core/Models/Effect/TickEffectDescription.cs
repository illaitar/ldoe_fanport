// PORTED_CLASS: Assets.Core.Models.Effect.TickEffectDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public class TickEffectDescription : EffectDescription
    {
        // PORTED_RVA: 0x5df63e8
        public double Time { get; }

        // PORTED_RVA: 0x5df63f0
        public IReward TickReward { get; }

        // PORTED_RVA: 0x5df63f8
        public IAmount Ticks { get; }

        // PORTED_RVA: 0x5df6400
        public int TicksInc { get; }

        // PORTED_RVA: 0x5df4874
        public TickEffectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TickReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("tick_reward"));
            Time = descrNode.GetDouble("time", 0.0);
            Ticks = BuildTypedDescription<IAmount>(descrNode.GetValue("ticks", (object)1));
            TicksInc = descrNode.GetInt("ticks_inc", 0);
        }
    }
}
