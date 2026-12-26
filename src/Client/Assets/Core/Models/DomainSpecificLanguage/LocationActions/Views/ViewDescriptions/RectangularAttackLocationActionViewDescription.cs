// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.RectangularAttackLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class RectangularAttackLocationActionViewDescription : WeaponAttackLocationActionViewDescription
    {
        public readonly bool ModifyTelegraphScale;

        // PORTED_RVA: 0x466cdcc
        public RectangularAttackLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ModifyTelegraphScale = descrNode.GetBool("modify_telegraph_scale", true);
        }
    }
}
