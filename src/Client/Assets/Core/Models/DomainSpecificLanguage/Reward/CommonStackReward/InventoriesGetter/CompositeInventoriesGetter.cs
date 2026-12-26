// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.CompositeInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class CompositeInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly List<IInventoriesGetter> _getters = new List<IInventoriesGetter>();

        // PORTED_RVA: 0x47428bc
        public CompositeInventoriesGetter(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("getters"))
            {
                _getters.Add(BuildTypedDescription<IInventoriesGetter>(node));
            }
        }

        // PORTED_RVA: 0x4742c90
        // PORTED_RVA: 0x4742d7c
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            for (int index = 0; index < _getters.Count; index++)
            {
                foreach (CommonInventoriesContext inventory in _getters[index].GetInventories(entity))
                {
                    yield return inventory;
                }
            }
        }
    }
}
