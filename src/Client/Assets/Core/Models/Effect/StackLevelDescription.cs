// PORTED_CLASS: Assets.Core.Models.Effect.StackLevelDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public class StackLevelDescription
    {
        // PORTED_RVA: 0x5df42dc
        public IReward StartReward { get; }

        // PORTED_RVA: 0x5df42e4
        public IReward StopReward { get; }

        // PORTED_RVA: 0x5df42ec
        public IReward TickReward { get; }

        // PORTED_RVA: 0x5df42f4
        public double TickPeriod { get; }

        // PORTED_RVA: 0x5df42fc
        public ProlongedStateStunDescription Stun { get; }

        // PORTED_RVA: 0x5df4304
        public List<StackModifierEntry> StatModifiers { get; }

        // PORTED_RVA: 0x5df38e8
        public StackLevelDescription(IDictionary<string, object> descrNode)
        {
            IDictionary<string, object> startNode = descrNode.TryGetNode("start_reward");
            if (startNode != null)
            {
                StartReward = FactoryManager.Factory.Build<IReward>(startNode.GetString("type", string.Empty), startNode);
            }

            IDictionary<string, object> stopNode = descrNode.TryGetNode("stop_reward");
            if (stopNode != null)
            {
                StopReward = FactoryManager.Factory.Build<IReward>(stopNode.GetString("type", string.Empty), stopNode);
            }

            IDictionary<string, object> tickNode = descrNode.TryGetNode("tick_reward");
            if (tickNode != null)
            {
                TickReward = FactoryManager.Factory.Build<IReward>(tickNode.GetString("type", string.Empty), tickNode);
            }

            TickPeriod = descrNode.GetDouble("tick_period", 1.0);
            if (descrNode.ContainsKey("stun"))
            {
                Stun = new ProlongedStateStunDescription(descrNode.GetNode("stun"));
            }

            if (descrNode.ContainsKey("modifiers"))
            {
                IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("modifiers");
                StatModifiers = new List<StackModifierEntry>(nodeList.Count);
                foreach (IDictionary<string, object> node in nodeList)
                {
                    StatModifiers.Add(new StackModifierEntry(node));
                }
            }
            else
            {
                StatModifiers = new List<StackModifierEntry>(0);
            }
        }
    }
}
