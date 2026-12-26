// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.AttackProjectileLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class AttackProjectileLocationActionViewDescription : SimpleLocationActionViewDescription
    {
        // PORTED_RVA: 0x46683bc
        public string ProjectilePoolKey { get; }

        // PORTED_RVA: 0x46683c4
        public AttackProjectileLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ProjectilePoolKey = descrNode.GetString("projectile_pool_key", string.Empty);
        }
    }
}
