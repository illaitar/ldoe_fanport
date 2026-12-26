// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.GetOnAtvLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class GetOnAtvLocationActionViewDescription : SimpleLocationActionViewDescription
    {
        // PORTED_RVA: 0x466ab68
        public string CharacterInAnimatorKey { get; }

        // PORTED_RVA: 0x466ab70
        public int CharacterInAnimatorIndex { get; }

        // PORTED_RVA: 0x466ab78
        public string TransportDriveAnimatorKey { get; }

        // PORTED_RVA: 0x466ab80
        public int TransportInAnimatorIndex { get; }

        // PORTED_RVA: 0x466ab88
        public GetOnAtvLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CharacterInAnimatorKey = descrNode.GetString("character_in_animator_key", string.Empty);
            CharacterInAnimatorIndex = descrNode.GetInt("character_in_animator_index", 0);
            TransportDriveAnimatorKey = descrNode.GetString("transport_drive_animator_key", string.Empty);
            TransportInAnimatorIndex = descrNode.GetInt("transport_in_animator_index", 0);
        }
    }
}
