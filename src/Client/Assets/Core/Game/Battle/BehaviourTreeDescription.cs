// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourTreeDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourTreeDescription : Description
    {
        public Dictionary<int, IBehaviourNodeDescription> Nodes = new Dictionary<int, IBehaviourNodeDescription>();
        private readonly IBehaviourNodeDescription _exitNode;

        // PORTED_RVA: 0x4a42c1c
        public int TreePriority { get; private set; }

        // PORTED_RVA: 0x4a42c24
        public string ActivateRequirementId { get; set; }

        // PORTED_RVA: 0x4a42c34
        public BehaviourTreeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("nodes"))
            {
                IBehaviourNodeDescription builtNode = FactoryManager.Factory.Build<IBehaviourNodeDescription>(node.GetString("type", ""), node);
                Nodes.Add(node.GetInt("id", 0), builtNode);
                if (builtNode.IsExitNode)
                {
                    _exitNode = builtNode;
                }
            }

            TreePriority = descrNode.GetInt("priority", 100);
            ActivateRequirementId = descrNode.GetString("activate_requirement_id", "false");
        }

        // PORTED_RVA: 0x4a4275c
        public bool Exit(BehaviourTreeContext treeContext)
        {
            return _exitNode != null && _exitNode.Run(treeContext);
        }

        // PORTED_RVA: 0x4a43234
        public void SetId(string id)
        {
            Id = id;
        }

        // PORTED_RVA: 0x4a4323c
        public void SetPriority(int treeTempPriority)
        {
            TreePriority = treeTempPriority;
        }

        // PORTED_RVA: 0x4a43244
        public void SetActivateRequirement(string requirementId)
        {
            ActivateRequirementId = requirementId;
        }
    }
}
