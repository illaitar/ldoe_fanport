// PORTED_CLASS: Assets.Core.Models.Effect.StackingEffectDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public class StackingEffectDescription : EffectDescription
    {
        // PORTED_RVA: 0x5df3490
        public IList<StackLevelDescription> Stacks { get; }

        // PORTED_RVA: 0x5df3498
        public StackingEffectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("stacks");
            List<StackLevelDescription> stacks = new List<StackLevelDescription>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                stacks.Add(new StackLevelDescription(node));
            }
            Stacks = stacks;
        }
    }
}
