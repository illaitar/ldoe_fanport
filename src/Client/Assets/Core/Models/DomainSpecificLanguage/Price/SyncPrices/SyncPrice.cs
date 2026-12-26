// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.SyncPrice
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices
{
    public class SyncPrice : TypedDescription, ISyncPrice, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x4512c30
        public string ResourceId { get; }

        // PORTED_RVA: 0x4512c38
        public IAmount Amount { get; }

        // PORTED_RVA: 0x4512c40
        public SyncPrice(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ResourceId = descrNode.GetString("resource");
            Amount = BuildTypedDescription<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x4512dcc
        public SyncPrice(string id, string resourceId, IAmount amount)
            : base(id, new Dictionary<string, object>())
        {
            ResourceId = resourceId;
            Amount = amount;
        }

        // PORTED_RVA: 0x4510ac4
        bool ISyncPrice.IsFree(Player player, IArguments aguments)
        {
            return Amount.Generate(player, aguments) <= 0.0;
        }

        // PORTED_RVA: 0x4510bf8
        bool ISyncPrice.Check(Player player, IArguments aguments)
        {
            if (((ISyncPrice)this).IsFree(player, aguments))
            {
                return true;
            }

            return (double)player.Context.SyncModels.UserModel.Resources[ResourceId].Amount >= Amount.Generate(player, aguments);
        }

        // PORTED_RVA: 0x4510ff8
        double ISyncPrice.GetAmount(IEntity entity, IArguments aguments)
        {
            return Amount.Generate(entity, aguments);
        }
    }
}
