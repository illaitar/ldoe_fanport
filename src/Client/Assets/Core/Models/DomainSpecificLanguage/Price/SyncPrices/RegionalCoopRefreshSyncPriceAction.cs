// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.RegionalCoopRefreshSyncPriceAction
using System;
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Message;
using Models.Message;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices
{
    public sealed class RegionalCoopRefreshSyncPriceAction : SyncPriceAction
    {
        private readonly string _coopLocationId;

        // PORTED_RVA: 0x4511120
        public RegionalCoopRefreshSyncPriceAction(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _coopLocationId = descrNode.GetString("coop_location_id");
        }

        // PORTED_RVA: 0x45119a0
        public override IMessage GetMessage(IEntity entity)
        {
            string seed = Guid.NewGuid().ToString();
            return new RefreshSingleLocationMessage(SyncPrice.ResourceId, (int)SyncPrice.GetAmount(entity), _coopLocationId, seed);
        }
    }
}
