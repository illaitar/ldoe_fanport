// PORTED_CLASS: LdoeClient.Models.Fields.ExpiringResourceField
using System;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Resource.Expiring;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models.Fields
{
    public class ExpiringResourceField : ResourceField, IExpiringResourceField, IResourceField, IField<long>, IListener
    {
        private readonly ExpiringResource _resource;
        private readonly IExpiringResourceDescription _description;

        // PORTED_RVA: 0x89abb7c
        public override long Value => _resource.Amount;

        // PORTED_RVA: 0x89abb9c
        public long ExpireTs
        {
            get
            {
                long begin = _description.Begin;
                long period = _description.Period;
                long count = (_resource.Ts - begin) / period;
                return begin + period * Math.Max(0L, count) + period;
            }
        }

        // PORTED_RVA: 0x89abcdc
        public bool IsMaximum => Value >= _description.Maximum;

        // PORTED_RVA: 0x89aba94
        public ExpiringResourceField(IUpdater<IEntity> updater, ExpiringResource resource) : base(updater, resource)
        {
            _resource = resource;
            _description = resource.Description;
        }
    }
}
