// PORTED_CLASS: Assets.Core.Manager.ModelViews.PriorityButtonModelState
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public abstract class PriorityButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x5843a44
        // PORTED_RVA: 0x5843a4c
        public int Priority { get; private set; }

        // PORTED_RVA: 0x583408c
        public PriorityButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Priority = descrNode.GetInt("priority");
        }
    }
}
