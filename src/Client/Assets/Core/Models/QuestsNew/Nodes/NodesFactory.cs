// PORTED_CLASS: Assets.Core.Models.QuestsNew.Nodes.NodesFactory
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.QuestsNew.Nodes
{
    public static class NodesFactory
    {
        // PORTED_RVA: 0x5c79f3c
        public static INode CreateNode(string type, IDictionary<string, object> descrNode, IDictionary<string, ITask> tasks, IDictionary<string, object> initNode)
        {
            if (type == "single")
            {
                return new SingleNode(descrNode, tasks, initNode);
            }

            if (type == "linear")
            {
                return new LinearNode(descrNode, tasks, initNode);
            }

            if (type == "parallel")
            {
                return new ParallelNode(descrNode, tasks, initNode);
            }

            return null;
        }

        // PORTED_RVA: 0x5c782e0
        public static IReadOnlyList<INode> CreateNodes(IEnumerable<IDictionary<string, object>> nodes, IDictionary<string, ITask> tasks, IDictionary<string, object> initNode)
        {
            return nodes.Select(node => CreateNode(node.GetString("type", string.Empty), node, tasks, initNode)).ToList();
        }
    }
}
