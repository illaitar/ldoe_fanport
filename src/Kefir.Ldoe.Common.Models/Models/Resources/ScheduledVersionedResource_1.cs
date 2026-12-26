// PORTED_CLASS: Models.Resources.ScheduledVersionedResource`1
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Resource;

namespace Models.Resources
{
    public class ScheduledVersionedResource<T> : Resource<T>, IScheduledVersionedResource, IResource, IDescribedModel<IResourceDescription>, IModel, IProperty, IIdentified, IDescribed<IResourceDescription> where T : IScheduledVersionedResourceDescription
    {
        private readonly LongProperty _occurrenceTs = new LongProperty("occurrence_ts", 0L);
        private readonly LongProperty _version = new LongProperty("version", 0L);

        // PORTED_RVA: 0x7a798a8
        public bool IsActive => _description.Schedule.IsActive(_entity.Context.Timers.NowObject);

        public override long Amount
        {
            // PORTED_RVA: 0x7a79cc0
            get
            {
                if (IsOutdated())
                {
                    Amount = 0L;
                }
                return _amount.Value;
            }
            // PORTED_RVA: 0x7a79d30
            set
            {
                _version.Value = _description.Version;
                long? currentOccurrence = _description.Schedule.GetCurrentOccurrence(_entity.Context.Timers.NowObject);
                if (currentOccurrence.HasValue)
                {
                    _occurrenceTs.Value = currentOccurrence.Value;
                }
                long oldAmount = _amount.Value;
                _amount.Value = value;
                CallAmountChanged(oldAmount, value);
            }
        }

        // PORTED_RVA: 0x7a79b30
        public ScheduledVersionedResource(string id, IEntity entity, T description)
            : base(id, entity, description)
        {
            _data.AddProperty(_occurrenceTs);
            _data.AddProperty(_version);
        }

        // PORTED_RVA: 0x7a7a104
        protected bool IsOutdated()
        {
            if (_version.Value != _description.Version)
            {
                return true;
            }
            long? currentOccurrence = _description.Schedule.GetCurrentOccurrence(_entity.Context.Timers.NowObject);
            if (!currentOccurrence.HasValue)
            {
                return false;
            }
            return currentOccurrence.Value != _occurrenceTs.Value;
        }
    }
}
