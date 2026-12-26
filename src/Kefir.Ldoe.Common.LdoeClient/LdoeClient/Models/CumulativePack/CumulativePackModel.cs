// PORTED_CLASS: LdoeClient.Models.CumulativePack.CumulativePackModel
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Expiring;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.CumulativePackDescription;
using Models.Model.CumulativePacks;
using Models.Model.Long;

namespace LdoeClient.Models.CumulativePack
{
    public class CumulativePackModel : ICumulativePackModel
    {
        private readonly ICumulativePackDescription _description;
        private readonly IResource _boughtPacksCount;
        private readonly ExpiringResource _packsLimit;
        private readonly IResource _pointsResource;
        private readonly ILong _pointsDiff;
        private readonly ICumulativePacks _packs;

        // PORTED_RVA: 0x89c0b40
        public ICumulativePackDescription Description => _description;

        // PORTED_RVA: 0x89c0b48
        public IResource BoughtPacksCount => _boughtPacksCount;

        // PORTED_RVA: 0x89c0b50
        public ExpiringResource PacksLimit => _packsLimit;

        // PORTED_RVA: 0x89c0b58
        public long Points => _pointsResource.Amount;

        // PORTED_RVA: 0x89c0bfc
        public long CurrentBattlePoints => _pointsDiff.Value;

        // PORTED_RVA: 0x89c0ca0
        public ICumulativePacks BoughtPacks => _packs;

        // PORTED_RVA: 0x89c02e0
        public CumulativePackModel(IUpdater<IUserEntity> updater)
        {
            _description = updater.Entity.Context.References.Get<ICumulativePackDescription>("cumulative_packs")["0"];
            var resources = updater.Entity.Resources;
            _boughtPacksCount = resources[_description.AmountResource];
            _packsLimit = resources.Get<ExpiringResource>(_description.ExpiringResource);
            _pointsResource = resources[_description.PointsResource];
            _pointsDiff = updater.Entity.CumulativePackPointsDiff;
            _packs = updater.Entity.CumulativePacks;
        }
    }
}
