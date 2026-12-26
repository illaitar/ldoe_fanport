// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.DamageAreaStaticTelegraphLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class DamageAreaStaticTelegraphLocationActionViewDescription : PlayerDamageAreaStaticLocationActionViewDescription
    {
        // PORTED_RVA: 0x4669e04
        public string TelegraphAreaPrefabId { get; }

        // PORTED_RVA: 0x4669e0c
        public float TelegraphRadius { get; }

        // PORTED_RVA: 0x4669e14
        public DamageAreaStaticTelegraphLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            string areaPrefabId = descrNode.GetString("area_prefab_id", "circle_area_field");
            TelegraphAreaPrefabId = descrNode.GetString("telegraph_area_prefab_id", areaPrefabId);
            TelegraphRadius = descrNode.GetFloat("telegraph_radius");
        }
    }
}
