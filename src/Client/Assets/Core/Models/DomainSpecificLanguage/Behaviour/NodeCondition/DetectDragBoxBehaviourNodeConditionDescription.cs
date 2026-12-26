// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DetectDragBoxBehaviourNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DetectDragBoxBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<DetectDragBoxBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46bc550
        public float Radius { get; }

        // PORTED_RVA: 0x46bc558
        public List<string> IgnoreIds { get; }

        // PORTED_RVA: 0x46bc560
        public bool CheckPath { get; }

        // PORTED_RVA: 0x46bc568
        public float PathIndent { get; }

        // PORTED_RVA: 0x46bc570
        public DetectDragBoxBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Radius = descrNode.GetFloat("radius", 0f);
            IgnoreIds = descrNode.GetStringList("ignore_ids");
            CheckPath = descrNode.GetBool("check_path", false);
            PathIndent = descrNode.GetFloat("path_indent", 0.4f);
        }
    }
}
