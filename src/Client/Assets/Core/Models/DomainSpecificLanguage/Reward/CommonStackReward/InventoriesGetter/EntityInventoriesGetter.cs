// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.EntityInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class EntityInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly List<string> _inventories;

        // PORTED_RVA: 0x4744208
        public EntityInventoriesGetter(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _inventories = descrNode.GetStringList("inventories");
        }

        // PORTED_RVA: 0x4744294
        // PORTED_RVA: 0x4744368
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            for (int index = 0; index < _inventories.Count; index++)
            {
                IInventories inventories = entity.TryGet<IInventories>(_inventories[index]);
                if (inventories != null)
                {
                    yield return CommonInventoriesContext.BuildEntityInventoriesContext(inventories, entity);
                }
            }
        }
    }
}
