// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.InsideBoundsNodeConditionDescriptionBase`1
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public abstract class InsideBoundsNodeConditionDescriptionBase<T> : BehaviourNodeConditionDescription<T> where T : class, IBehaviourNodeCondition, new()
    {
        // PORTED_RVA: 0x6cf73fc
        public Bounds Bounds { get; }

        // PORTED_RVA: 0x6cf7410
        public InsideBoundsNodeConditionDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            List<float> boundsList = descrNode.GetFloatList("bounds");
            float x = boundsList[0];
            float z = boundsList[1];
            float width = boundsList[2];
            float height = boundsList[3];
            Bounds = new Bounds(new Vector3(x + width * 0.5f, 0f, z + height * 0.5f), new Vector3(width, 0f, height));
        }
    }
}
