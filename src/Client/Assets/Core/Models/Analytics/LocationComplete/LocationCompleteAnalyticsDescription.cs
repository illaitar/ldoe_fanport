// PORTED_CLASS: Assets.Core.Models.Analytics.LocationComplete.LocationCompleteAnalyticsDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Analytics.LocationComplete
{
    public sealed class LocationCompleteAnalyticsDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly Dictionary<string, string> _transportLabels;

        // PORTED_RVA: 0x5f5c86c
        public bool SendToDevToDev { get; }

        // PORTED_RVA: 0x5f5c874
        public bool SendToFluent { get; }

        // PORTED_RVA: 0x5f5c87c
        public string Category { get; }

        // PORTED_RVA: 0x5f5c884
        public HashSet<string> DroneAvatars { get; }

        // PORTED_RVA: 0x5f5c88c
        public HashSet<string> DogAvatars { get; }

        // PORTED_RVA: 0x5f5c894
        public LocationCompleteAnalyticsDescription(IDictionary<string, object> descrNode)
            : base("location_complete", descrNode)
        {
            SendToDevToDev = descrNode.GetBool("send_to_dev_to_dev", true);
            SendToFluent = descrNode.GetBool("send_to_fluent", true);
            Category = descrNode.GetString("category", "location_complete");
            DroneAvatars = descrNode.GetHashSetString("drone_avatars");
            DogAvatars = descrNode.GetHashSetString("dog_avatars");
            _transportLabels = descrNode.TryGetDictionary("transport_labels");
        }

        // PORTED_RVA: 0x5f5ca3c
        public string GetTransportLabel(string transportType)
        {
            if (string.IsNullOrEmpty(transportType))
            {
                return string.Empty;
            }
            if (!_transportLabels.TryGetValue(transportType, out string result))
            {
                return transportType;
            }
            return result;
        }
    }
}
