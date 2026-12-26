// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.ExternalInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class ExternalInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly string _id;

        // PORTED_RVA: 0x474477c
        public ExternalInventoriesGetter(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _id = descrNode.GetString("id", "");
        }

        // PORTED_RVA: 0x4744820
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            return entity.Context.References.InventoriesGetters[_id].InventoriesGetter.GetInventories(entity);
        }
    }
}
