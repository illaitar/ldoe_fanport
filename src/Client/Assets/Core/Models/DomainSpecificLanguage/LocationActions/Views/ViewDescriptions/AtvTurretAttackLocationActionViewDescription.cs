// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.AtvTurretAttackLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    internal class AtvTurretAttackLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x4668680
        public string Animation { get; }

        // PORTED_RVA: 0x4668688
        public AtvTurretAttackLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Animation = descrNode.GetString("animation", string.Empty);
        }
    }
}
