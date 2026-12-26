// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LimitedResourceDecreaseAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class LimitedResourceDecreaseAmount : Amount
    {
        private readonly string _resourceCollection;
        private readonly string _resource;

        // PORTED_RVA: 0x47d6b4c
        public LimitedResourceDecreaseAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resourceCollection = descrNode.GetString("resource_collection", "resources");
            _resource = descrNode.GetString("resource", string.Empty);
        }

        // PORTED_RVA: 0x47d6c30
        public IResource GetResource(IEntity entity)
        {
            return entity.Get<IResourceCollection>(_resourceCollection).Get<LimitedResource>(_resource);
        }

        // PORTED_RVA: 0x47d6d8c
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IResourceCollection>(_resourceCollection).Get<LimitedResource>(_resource).DecreaseAmount;
        }
    }
}
