// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter.CompositeStacksFilter
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter
{
    public class CompositeStacksFilter : StacksFilterBase
    {
        private readonly IList<IStacksFilter> _filters;

        // PORTED_RVA: 0x4740128
        public CompositeStacksFilter(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("filters");
            _filters = new List<IStacksFilter>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                _filters.Add(BuildTypedDescription<IStacksFilter>(node));
            }
        }

        // PORTED_RVA: 0x47405a4
        public override bool Check(ref InventoryStackContext stack)
        {
            if (_filters.Count == 0)
            {
                return true;
            }
            foreach (IStacksFilter filter in _filters)
            {
                if (!filter.Check(ref stack))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
