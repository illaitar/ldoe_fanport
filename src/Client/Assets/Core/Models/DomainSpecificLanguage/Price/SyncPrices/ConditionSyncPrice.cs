// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.ConditionSyncPrice
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices
{
    public class ConditionSyncPrice : TypedDescription, ISyncPrice, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x45105c8
        public string ResourceId => GetResourceId(GameManager.Instance.Player, GameManager.Instance.EntityContext.Arguments);

        // PORTED_RVA: 0x451072c
        public IAmount Amount => GetAmount(GameManager.Instance.Player, GameManager.Instance.EntityContext.Arguments);

        // PORTED_RVA: 0x4510894
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x451089c
        public ISyncPrice TruePrice { get; }

        // PORTED_RVA: 0x45108a4
        public ISyncPrice FalsePrice { get; }

        // PORTED_RVA: 0x45108ac
        public ConditionSyncPrice(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Requirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
            TruePrice = BuildTypedDescription<ISyncPrice>(id, descrNode.GetNode("true_price"));
            FalsePrice = BuildTypedDescription<ISyncPrice>(id, descrNode.GetNode("false_price"));
        }

        // PORTED_RVA: 0x451066c
        public string GetResourceId(IEntity entity, IArguments arguments = default)
        {
            return GetPrice(entity, arguments).ResourceId;
        }

        // PORTED_RVA: 0x45107d0
        public IAmount GetAmount(IEntity entity, IArguments arguments = default)
        {
            return GetPrice(entity, arguments).Amount;
        }

        // PORTED_RVA: 0x45109f4
        public ISyncPrice GetPrice(IEntity entity, IArguments arguments = default)
        {
            if (!Requirement.Check(entity, arguments))
            {
                return FalsePrice;
            }

            return TruePrice;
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
