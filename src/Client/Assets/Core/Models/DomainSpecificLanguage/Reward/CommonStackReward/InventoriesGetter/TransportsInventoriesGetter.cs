// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.TransportsInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Transport;
using Core.Models.Typed;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class TransportsInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x4748a48
        public TransportsInventoriesGetter(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
        }

        // PORTED_RVA: 0x4748aa4
        // PORTED_RVA: 0x4748b84
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            foreach (TransportModel transport in entity.Context.Player.Transport.GetAllTransport())
            {
                yield return CommonInventoriesContext.BuildSimpleInventoriesContext(InventoriesContextTypes.Transport, transport.Inventories, entity.Context.Player);
                yield return CommonInventoriesContext.BuildSimpleInventoriesContext(InventoriesContextTypes.Transport, transport.DragBoxInventories, entity.Context.Player);
            }
        }
    }
}
