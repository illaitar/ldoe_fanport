// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.ActiveSyncActionAmountPresenter
using System;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Models.Prices;
using Models.Rewards;
using Models.SyncActions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices
{
    public class ActiveSyncActionAmountPresenter : IAmount, ITyped
    {
        private readonly string _activeSyncActionId;

        // PORTED_RVA: 0x450e27c
        public string Type { get; }

        // PORTED_RVA: 0x450e284
        public ActiveSyncActionAmountPresenter(string activeSyncActionId)
        {
            _activeSyncActionId = activeSyncActionId;
        }

        // PORTED_RVA: 0x450e2b4
        public double Generate(IEntity entity, IArguments arguments = default)
        {
            global::Models.Prices.ISyncPrice price = entity.Context.SyncModels.UserEntities.UserEntity.Context.References.Get<ISyncAction>("actions")[_activeSyncActionId].Price;
            return PriceHelper.ExtractAmount(price, new global::Models.Rewards.EntityContext(entity.Context.SyncModels.UserEntities.UserEntity, new Random()));
        }
    }
}
