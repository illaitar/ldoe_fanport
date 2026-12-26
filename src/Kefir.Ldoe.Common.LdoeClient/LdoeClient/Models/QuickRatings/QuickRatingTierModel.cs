// PORTED_CLASS: LdoeClient.Models.QuickRatings.QuickRatingTierModel
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.References;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.QuickRatingTier;

namespace LdoeClient.Models.QuickRatings
{
    public class QuickRatingTierModel : IQuickRatingTierModel
    {
        private readonly IUpdater<IUserEntity> _updater;
        private readonly IReadOnlyCollection<IQuickRatingTierDescription> _tiers;

        // PORTED_RVA: 0x89773e4
        public IQuickRatingTierDescription Tier => _updater.Entity.QuickRatingTier.Value ?? _tiers["0"];

        // PORTED_RVA: 0x897761c
        public IQuickRatingTierDescription NextTier => IsMaxTier ? Tier : _tiers[int.Parse(Tier.Id) + 1];

        // PORTED_RVA: 0x897776c
        public bool IsMaxTier => int.Parse(Tier.Id) + 1 == _tiers.Count;

        // PORTED_RVA: 0x89772d8
        public QuickRatingTierModel(IUpdater<IUserEntity> updater, IReferences references)
        {
            _updater = updater;
            _tiers = references.Get<IQuickRatingTierDescription>("quick_rating_tiers");
        }
    }
}
