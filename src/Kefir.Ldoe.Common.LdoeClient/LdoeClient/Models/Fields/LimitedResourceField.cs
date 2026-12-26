// PORTED_CLASS: LdoeClient.Models.Fields.LimitedResourceField
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Limited;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models.Fields
{
    public class LimitedResourceField : Field<long>, IResourceField, IField<long>, IListener
    {
        private readonly LimitedResource _resource;

        // PORTED_RVA: 0x89acfc4
        public override long Value => _resource.Amount;

        // PORTED_RVA: 0x89acfe4
        public long Maximum => _resource.Description.Maximum;

        // PORTED_RVA: 0x89ad098
        public bool IsMaximum => Value == Maximum;

        // PORTED_RVA: 0x89ad0d0
        public string Id => _resource.Description.Id;

        // PORTED_RVA: 0x89acd78
        public LimitedResourceField(IUpdater<IEntity> updater, LimitedResource resource) : base(updater)
        {
            _resource = resource;
        }

        // PORTED_RVA: 0x89acde4
        public override void AddListener()
        {
            base.AddListener();
            _resource.AmountChanged += OnAmountChanged;
        }

        // PORTED_RVA: 0x89acea8
        private void OnAmountChanged(IResource resource, long oldAmount, long newAmount)
        {
            MarkDirty(oldAmount);
        }

        // PORTED_RVA: 0x89acf00
        public override void RemoveListener()
        {
            base.RemoveListener();
            _resource.AmountChanged -= OnAmountChanged;
        }
    }
}
