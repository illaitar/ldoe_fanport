// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.SyncPriceActionExtensions
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices
{
    public static class SyncPriceActionExtensions
    {
        // PORTED_RVA: 0x45143fc
        public static bool CheckPriceIsFree(this ISyncPrice actionSyncPrice, IEntity entity)
        {
            return actionSyncPrice.Amount.Generate(entity, entity.Context.Arguments) <= 0.0;
        }
    }
}
