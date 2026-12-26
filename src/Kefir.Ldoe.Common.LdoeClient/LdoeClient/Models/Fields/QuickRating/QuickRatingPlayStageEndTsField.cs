// PORTED_CLASS: LdoeClient.Models.Fields.QuickRating.QuickRatingPlayStageEndTsField
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.QuickRatingGroup;

namespace LdoeClient.Models.Fields.QuickRating
{
    public class QuickRatingPlayStageEndTsField : Field<long>
    {
        private readonly IQuickRatingGroup _group;

        // PORTED_RVA: 0x89b4038
        public override long Value => _group.EndTs;

        // PORTED_RVA: 0x89b3c44
        public QuickRatingPlayStageEndTsField(IUpdater<IUserEntity> updater) : base(updater)
        {
            _group = updater.Entity.QuickRatingGroup;
        }

        // PORTED_RVA: 0x89b3d9c
        private void OnEndTsChanged(IQuickRatingGroup group, long oldValue, long newValue)
        {
            if (oldValue != newValue)
            {
                MarkDirty(oldValue);
            }
        }

        // PORTED_RVA: 0x89b3e10
        public override void AddListener()
        {
            base.AddListener();
            _group.EndTsChanged += OnEndTsChanged;
        }

        // PORTED_RVA: 0x89b3f24
        public override void RemoveListener()
        {
            base.RemoveListener();
            _group.EndTsChanged -= OnEndTsChanged;
        }
    }
}
