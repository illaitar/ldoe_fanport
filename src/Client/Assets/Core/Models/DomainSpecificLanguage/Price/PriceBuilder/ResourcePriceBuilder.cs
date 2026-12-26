// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.PriceBuilder.ResourcePriceBuilder
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.PriceBuilder
{
    public class ResourcePriceBuilder : PriceBuilder
    {
        private readonly string _resource;

        // PORTED_RVA: 0x4516928
        public ResourcePriceBuilder(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource");
        }

        // PORTED_RVA: 0x45169b4
        public override double Generate(IEntity entity, IArguments arguments = default)
        {
            return Calculator.Number(GetResource(entity).GetAmount());
        }

        // PORTED_RVA: 0x4516bd8
        public override void Pay(IEntity entity, IArguments arguments = default)
        {
            IResource resource = GetResource(entity);
            double num = Generate(entity, arguments);
            resource.SetAmount(resource.GetAmount() - num);
        }

        // PORTED_RVA: 0x4516aec
        private IResource GetResource(IEntity entity)
        {
            return entity.Get<ResourceCollection>("resources")[_resource];
        }
    }
}
