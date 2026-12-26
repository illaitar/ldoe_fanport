// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DetectClosestLocationObjectTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class DetectClosestLocationObjectTreeNodeDescription : BehaviourTreeNodeDescription<DetectClosestLocationObjectTreeNode>
    {
        // PORTED_RVA: 0x46845ac
        public List<ILabel> LocationObjectIds { get; }

        // PORTED_RVA: 0x46845b4
        public bool CheckHealthComponent { get; }

        // PORTED_RVA: 0x46845bc
        public float SqrDetectRadius { get; }

        // PORTED_RVA: 0x46845c4
        public DetectClosestLocationObjectTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IList<object> rawList = descrNode.GetArray("location_object_ids");
            LocationObjectIds = new List<ILabel>(rawList.Count);
            foreach (object item in rawList)
            {
                LocationObjectIds.Add(BuildTypedDescription<ILabel>((IDictionary<string, object>)item));
            }

            CheckHealthComponent = descrNode.GetBool("check_health_component", true);
            float radius = descrNode.GetFloat("detect_radius", 0f);
            SqrDetectRadius = radius * radius;
        }
    }
}
