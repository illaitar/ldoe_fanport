// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.GetOffAtvLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class GetOffAtvLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466a9f8
        public float Distance { get; }

        // PORTED_RVA: 0x466aa00
        public Vector3 Extends { get; }

        // PORTED_RVA: 0x466aa0c
        public string CharacterOutAnimatorKey { get; }

        // PORTED_RVA: 0x466aa14
        public string TransportOutAnimatorKey { get; }

        // PORTED_RVA: 0x466aa1c
        public GetOffAtvLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Distance = descrNode.GetFloat("distance", 0.6f);
            Extends = descrNode.GetVector3("extends", new Vector3(0.3f, 0.5f, 0.5f));
            CharacterOutAnimatorKey = descrNode.GetString("character_out_animator_key", string.Empty);
            TransportOutAnimatorKey = descrNode.GetString("transport_out_animator_key", string.Empty);
        }
    }
}
