// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.FlyProjectileLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class FlyProjectileLocationActionViewDescription : SimpleLocationActionViewDescription
    {
        // PORTED_RVA: 0x466a8c4
        // PORTED_RVA: 0x466a8cc
        public string ProjectilePoolId { get; private set; }

        // PORTED_RVA: 0x466a8d4
        public FlyProjectileLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ProjectilePoolId = descrNode.GetString("projectile_pool_id", string.Empty);
        }
    }
}
