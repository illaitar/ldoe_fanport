// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.StaticTransportLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class StaticTransportLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466e638
        public string TransportStopSound { get; }

        // PORTED_RVA: 0x466e640
        public string TransportStartSound { get; }

        // PORTED_RVA: 0x466e648
        public string CharacterInAnimatorKey { get; }

        // PORTED_RVA: 0x466e650
        public string TransportDriveAnimatorKey { get; }

        // PORTED_RVA: 0x466e658
        public string CharacterOutAnimatorKey { get; }

        // PORTED_RVA: 0x466e660
        public string TransportTrackAnimatorKey { get; }

        // PORTED_RVA: 0x466e668
        public HashSet<string> LocationsToAdjustYPosition { get; }

        // PORTED_RVA: 0x466e670
        public StaticTransportLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TransportStopSound = descrNode.GetString("transport_stop_sound", string.Empty);
            TransportStartSound = descrNode.GetString("transport_start_sound", string.Empty);
            CharacterInAnimatorKey = descrNode.GetString("character_in_animator_key", string.Empty);
            TransportDriveAnimatorKey = descrNode.GetString("transport_drive_animator_key", string.Empty);
            CharacterOutAnimatorKey = descrNode.GetString("character_out_animator_key", string.Empty);
            TransportTrackAnimatorKey = descrNode.GetString("transport_track_animator_key", string.Empty);
            LocationsToAdjustYPosition = descrNode.GetHashSetString("locations_to_adjust_y_position");
        }
    }
}
