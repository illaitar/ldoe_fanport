// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.TransportsWithPlayerInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Transport;
using Core.Models.Typed;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class TransportsWithPlayerInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x474930c
        public TransportsWithPlayerInventoriesGetter(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
        }

        // PORTED_RVA: 0x4749368
        // PORTED_RVA: 0x4749420
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            TransportModel transportModel = entity.Context.Player.Transport.GetGlobalMapTransport();
            if (transportModel != null)
            {
                yield return CommonInventoriesContext.BuildSimpleInventoriesContext(InventoriesContextTypes.Transport, transportModel.Inventories, entity.Context.Player);
                yield return CommonInventoriesContext.BuildSimpleInventoriesContext(InventoriesContextTypes.Transport, transportModel.DragBoxInventories, entity.Context.Player);
            }
        }
    }
}
