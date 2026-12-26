// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter.CompositeInventoriesFilter
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter
{
    public class CompositeInventoriesFilter : IInventoriesFilter
    {
        private readonly List<IInventoriesFilter> _filters;

        // PORTED_RVA: 0x4749844
        public CompositeInventoriesFilter(IDictionary<string, object> descrNode)
        {
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("filters");
            _filters = new List<IInventoriesFilter>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                _filters.Add(FactoryManager.Factory.Build<IInventoriesFilter>(node.GetString("type", ""), node));
            }
        }

        // PORTED_RVA: 0x4749d88
        public bool Check(ref CommonInventoriesContext context)
        {
            foreach (IInventoriesFilter filter in _filters)
            {
                if (!filter.Check(ref context))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
