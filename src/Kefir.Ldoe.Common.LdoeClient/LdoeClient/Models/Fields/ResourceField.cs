// PORTED_CLASS: LdoeClient.Models.Fields.ResourceField
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Resource;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models.Fields
{
    public class ResourceField : Field<long>, IResourceField, IField<long>, IListener
    {
        private readonly IResource _resource;

        // PORTED_RVA: 0x89adcfc
        public override long Value => _resource.Amount;

        // PORTED_RVA: 0x89adda0
        public string Id => _resource.Description.Id;

        // PORTED_RVA: 0x89abb10
        public ResourceField(IUpdater<IEntity> updater, IResource resource) : base(updater)
        {
            _resource = resource;
        }

        // PORTED_RVA: 0x89ada64
        public override void AddListener()
        {
            base.AddListener();
            _resource.AmountChanged += OnAmountChanged;
        }

        // PORTED_RVA: 0x89adb74
        private void OnAmountChanged(IResource resource, long oldAmount, long newAmount)
        {
            if (oldAmount != newAmount)
            {
                MarkDirty(oldAmount);
            }
        }

        // PORTED_RVA: 0x89adbe8
        public override void RemoveListener()
        {
            _resource.AmountChanged -= OnAmountChanged;
            base.RemoveListener();
        }
    }
}
