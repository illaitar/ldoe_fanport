// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SyncLastChangeResourceAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SyncLastChangeResourceAmount : Amount
    {
        public string Resource
        {
            // PORTED_RVA: 0x47eaa08
            get;
        }

        // PORTED_RVA: 0x47eaa10
        public SyncLastChangeResourceAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Resource = descrNode.GetString("resource", string.Empty);
        }

        // PORTED_RVA: 0x47eaaa0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            (bool found, HybridServerVersionedResource resource) = GetClientResource(entity);
            return found ? resource.GetLastChangeAmount() : 0.0;
        }

        // PORTED_RVA: 0x47eaad0
        public (bool, HybridServerVersionedResource) GetClientResource(IEntity entity)
        {
            if (entity.Context.Player.Resources.TryGetValue(Resource, out IResource res)
                && res is HybridServerVersionedResource hybridResource)
            {
                return (true, hybridResource);
            }
            return (false, null);
        }
    }
}
