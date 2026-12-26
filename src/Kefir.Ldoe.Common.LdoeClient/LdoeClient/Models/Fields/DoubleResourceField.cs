// PORTED_CLASS: LdoeClient.Models.Fields.DoubleResourceField
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.DoubleResource;

namespace LdoeClient.Models.Fields
{
    public class DoubleResourceField : Field<double>, IDoubleResourceField, IField<double>, IListener
    {
        private readonly IDoubleResource _resource;

        // PORTED_RVA: 0x89ab9f0
        public override double Value => _resource.Amount;

        // PORTED_RVA: 0x89ab708
        public DoubleResourceField(IUpdater<IEntity> updater, IDoubleResource resource) : base(updater)
        {
            _resource = resource;
        }

        // PORTED_RVA: 0x89ab774
        public override void AddListener()
        {
            base.AddListener();
            _resource.AmountChanged += OnAmountChanged;
        }

        // PORTED_RVA: 0x89ab884
        protected void OnAmountChanged(IDoubleResource resource, double oldAmount, double newAmount)
        {
            MarkDirty(oldAmount);
        }

        // PORTED_RVA: 0x89ab8dc
        public override void RemoveListener()
        {
            base.RemoveListener();
            _resource.AmountChanged -= OnAmountChanged;
        }
    }
}
