// PORTED_CLASS: LdoeClient.Models.Fields.QuickRating.QuickRatingIsActiveField
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.QuickRatingGroup;

namespace LdoeClient.Models.Fields.QuickRating
{
    public class QuickRatingIsActiveField : PredictedField<bool>
    {
        private readonly IQuickRatingGroup _group;

        // PORTED_RVA: 0x89b3ba0
        protected override bool OriginalValue => _group.IsActive;

        // PORTED_RVA: 0x89b37cc
        public QuickRatingIsActiveField(IPredictionUpdater<IUserEntity> updater) : base(updater)
        {
            _group = updater.Entity.QuickRatingGroup;
        }

        // PORTED_RVA: 0x89b3924
        private void OnActiveChanged(IQuickRatingGroup model, bool oldvalue, bool newvalue)
        {
            TryMarkDirty(oldvalue);
        }

        // PORTED_RVA: 0x89b397c
        public override void AddListener()
        {
            base.AddListener();
            _group.ActiveChanged += OnActiveChanged;
        }

        // PORTED_RVA: 0x89b3a8c
        public override void RemoveListener()
        {
            base.RemoveListener();
            _group.ActiveChanged -= OnActiveChanged;
        }
    }
}
