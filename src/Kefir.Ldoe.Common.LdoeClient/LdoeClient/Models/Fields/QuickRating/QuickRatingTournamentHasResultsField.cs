// PORTED_CLASS: LdoeClient.Models.Fields.QuickRating.QuickRatingTournamentHasResultsField
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.QuickRatingGroup;
using Models.Model.QuickRatingItem;

namespace LdoeClient.Models.Fields.QuickRating
{
    public class QuickRatingTournamentHasResultsField : Field<bool>
    {
        private readonly IQuickRatingGroup _group;
        private new bool _oldValue;

        // PORTED_RVA: 0x89b4808
        public override bool Value => _group.ResultItems.Count > 0;

        // PORTED_RVA: 0x89b40dc
        public QuickRatingTournamentHasResultsField(IUpdater<IEntity> updater) : base(updater)
        {
            _group = updater.Entity.Get<IQuickRatingGroup>("qr_group");
        }

        // PORTED_RVA: 0x89b4264
        public override void AddListener()
        {
            base.AddListener();
            _oldValue = Value;
            _group.ResultItems.Added += OnChanged;
            _group.ResultItems.Removed += OnChanged;
        }

        // PORTED_RVA: 0x89b44fc
        private void OnChanged(ICollectionModel<IQuickRatingItem> model, IQuickRatingItem item)
        {
            if (_oldValue != Value)
            {
                MarkDirty(_oldValue);
                _oldValue = Value;
            }
        }

        // PORTED_RVA: 0x89b4584
        public override void RemoveListener()
        {
            base.RemoveListener();
            _group.ResultItems.Added -= OnChanged;
            _group.ResultItems.Removed -= OnChanged;
        }
    }
}
