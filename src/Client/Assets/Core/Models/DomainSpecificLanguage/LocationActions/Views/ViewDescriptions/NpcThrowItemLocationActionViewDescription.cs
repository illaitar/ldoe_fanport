// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.NpcThrowItemLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class NpcThrowItemLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466be04
        public string PoolItemId { get; }

        // PORTED_RVA: 0x466be0c
        public bool HideTelegraphs { get; }

        // PORTED_RVA: 0x466be14
        public string AreaPrefabId { get; }

        // PORTED_RVA: 0x466be1c
        public float Radius { get; }

        // PORTED_RVA: 0x466be24
        public float AnimationSpeed { get; }

        // PORTED_RVA: 0x466be2c
        public NpcThrowItemLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PoolItemId = descrNode.GetString("pool_item_id", string.Empty);
            HideTelegraphs = descrNode.GetBool("hide_telegraphs");
            AreaPrefabId = descrNode.GetString("area_prefab_id", string.Empty);
            Radius = descrNode.GetFloat("radius");
            AnimationSpeed = descrNode.GetFloat("animation_speed", 1f);
        }
    }
}
