// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ResourceAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class ResourceAmount : Amount
    {
        private string Resource
        {
            // PORTED_RVA: 0x47e4a14
            get;
            // PORTED_RVA: 0x47e4a1c
            set;
        }

        private string ArgumentsKey
        {
            // PORTED_RVA: 0x47e4a24
            get;
            // PORTED_RVA: 0x47e4a2c
            set;
        }

        // PORTED_RVA: 0x47e4a34
        public ResourceAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Resource = descrNode.GetString("resource", string.Empty);
            ArgumentsKey = descrNode.GetString("arguments_key", string.Empty);
        }

        // PORTED_RVA: 0x47e4b04
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return GetResource(entity, arguments).GetAmount();
        }

        // PORTED_RVA: 0x47e4bc8
        public IResource GetResource(IEntity entity, IArguments arguments = null)
        {
            IResourceCollection resources = entity.Get<IResourceCollection>("resources");
            if (!resources.TryGetValue(Resource, out IResource res))
            {
                res = resources.GetValue<IResource>(arguments.GetString(ArgumentsKey, string.Empty), null);
            }
            return res;
        }
    }
}
