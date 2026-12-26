// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.C4ExplosiveLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public sealed class C4ExplosiveLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x46688c8
        public string DestroySound { get; }

        // PORTED_RVA: 0x46688d0
        public string C4PoolId { get; }

        // PORTED_RVA: 0x46688d8
        public C4ExplosiveLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DestroySound = descrNode.GetString("destroy_sound", string.Empty);
            C4PoolId = descrNode.GetString("c4_pool_id", "c4_planted");
        }
    }
}
