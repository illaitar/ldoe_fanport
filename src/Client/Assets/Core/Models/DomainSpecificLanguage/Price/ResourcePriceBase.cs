// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.ResourcePriceBase
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public abstract class ResourcePriceBase : Price, IResourcePrice, IPrice, ITyped
    {
        private readonly string _resource;

        // PORTED_RVA: 0x450d544
        public string ResourceId => _resource;

        // PORTED_RVA: 0x450d3cc
        protected ResourcePriceBase(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource");
        }

        // PORTED_RVA: 0x450d54c
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            return GetResource(entity).GetAmount() >= (double)(GetAmountValue(entity, arguments) * count);
        }

        public abstract int GetAmountValue(IEntity entity, IArguments arguments = default);

        // PORTED_RVA: 0x450d7bc
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            IResource resource = GetResource(entity);
            double amount = resource.GetAmount();
            int num = GetAmountValue(entity, arguments) * count;
            resource.SetAmount(amount - (double)num);
            return new PaymentResult(amount >= (double)num);
        }

        // PORTED_RVA: 0x450d64c
        public IResource GetResource(IEntity entity)
        {
            return entity.Get<IResourceCollection>("resources").Get<IResource>(_resource);
        }
    }
}
