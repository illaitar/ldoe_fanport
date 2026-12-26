// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ExpiringResourceEndTsAmount
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class ExpiringResourceEndTsAmount : Amount
    {
        private readonly string _expiringResource;

        // PORTED_RVA: 0x47d1100
        public ExpiringResourceEndTsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _expiringResource = descrNode.GetString("expiring_resource", string.Empty);
        }

        // PORTED_RVA: 0x47d118c
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            ExpiringResource resource = entity.Get<IResourceCollection>("resources").Get<ExpiringResource>(_expiringResource);
            double now = GameManager.Instance.TsNow.Now;
            int periods = (int)((now - resource.Begin) / resource.Period) + 1;
            return resource.Begin + (long)periods * resource.Period;
        }

        // PORTED_RVA: 0x47d1438
        public IResource GetResource(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IResourceCollection>("resources").Get<IResource>(_expiringResource);
        }
    }
}
