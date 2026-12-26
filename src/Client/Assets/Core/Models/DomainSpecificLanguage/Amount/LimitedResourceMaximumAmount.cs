// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LimitedResourceMaximumAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class LimitedResourceMaximumAmount : Amount
    {
        private string Property
        {
            // PORTED_RVA: 0x47d6ef4
            get;
            // PORTED_RVA: 0x47d6efc
            set;
        }

        private string Resource
        {
            // PORTED_RVA: 0x47d6f04
            get;
            // PORTED_RVA: 0x47d6f0c
            set;
        }

        private string ArgumentsKey
        {
            // PORTED_RVA: 0x47d6f14
            get;
            // PORTED_RVA: 0x47d6f1c
            set;
        }

        // PORTED_RVA: 0x47d6f24
        public LimitedResourceMaximumAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Resource = descrNode.GetString("resource", string.Empty);
            Property = descrNode.GetString("property", "resources");
            ArgumentsKey = descrNode.GetString("arguments_key", string.Empty);
        }

        // PORTED_RVA: 0x47d7048
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return ((LimitedResource)GetResource(entity, arguments)).Maximum;
        }

        // PORTED_RVA: 0x47d70ec
        public IResource GetResource(IEntity entity, IArguments arguments = null)
        {
            IResourceCollection resources = entity.Get<IResourceCollection>(Property);
            if (!resources.TryGetValue(Resource, out IResource res))
            {
                if (arguments == null)
                {
                    return null;
                }
                res = resources.GetValue<IResource>(arguments.GetString(ArgumentsKey, string.Empty), null);
            }
            return res;
        }
    }
}
