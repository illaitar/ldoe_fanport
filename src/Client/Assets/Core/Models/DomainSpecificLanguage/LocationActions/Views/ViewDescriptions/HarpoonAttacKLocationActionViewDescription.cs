// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.HarpoonAttacKLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class HarpoonAttacKLocationActionViewDescription : WeaponAttackLocationActionViewDescription
    {
        // PORTED_RVA: 0x466accc
        public string PoolKey { get; }

        // PORTED_RVA: 0x466acd4
        public Vector3 ArrowOffset { get; }

        // PORTED_RVA: 0x466ace0
        public HarpoonAttacKLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PoolKey = descrNode.GetString("pool_key", string.Empty);
            ArrowOffset = descrNode.GetVector3("arrow_offset");
        }
    }
}
