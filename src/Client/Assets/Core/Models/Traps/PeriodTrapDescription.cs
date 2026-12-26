// PORTED_CLASS: Assets.Core.Models.Traps.PeriodTrapDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Traps
{
    public class PeriodTrapDescription : TrapDescription
    {
        public double Cooldown { get; private set; }
        public double Time { get; private set; }
        public double Delay { get; private set; }
        public IList<string> Equip { get; private set; }
        public int EquipReceiveDamage { get; private set; }
        public IReward TargetPeriodReward { get; private set; }

        // PORTED_RVA: 0x5b8071c
        public PeriodTrapDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Cooldown = descrNode.GetDouble("cooldown", 0.0);
            Time = descrNode.GetDouble("time", 0.0);
            Delay = descrNode.GetDouble("delay", 1.0);
            EquipReceiveDamage = descrNode.GetInt("equip_receive_damage", 1);
            Equip = descrNode.ContainsKey("equip") ? descrNode.GetStringList("equip") : new List<string>();
            TargetPeriodReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("target_period_reward"));
        }
    }
}
