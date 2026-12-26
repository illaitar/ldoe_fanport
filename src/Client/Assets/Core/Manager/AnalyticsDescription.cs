// PORTED_CLASS: Assets.Core.Manager.AnalyticsDescription
using System.Collections.Generic;
using Assets.Core.Models.Analytics.Aggeration;
using Assets.Core.Models.Analytics.LocationComplete;
using Assets.Core.Models.Analytics.RadioDefence;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Manager
{
    public class AnalyticsDescription : Description
    {
        // PORTED_RVA: 0x578831c
        public Descriptions<LocationTriggerAnalyticsDescription> Triggers { get; }

        // PORTED_RVA: 0x5788324
        // PORTED_RVA: 0x578832c
        public Dictionary<string, string> GlobalMapLocationAliases { get; private set; }

        // PORTED_RVA: 0x5788334
        public List<ClientResourceAnalyticsObserverDescription> ClientResourcesObserverList { get; } = new List<ClientResourceAnalyticsObserverDescription>();

        // PORTED_RVA: 0x578833c
        public List<string> IgnoredCategories { get; }

        // PORTED_RVA: 0x5788344
        public AnalyticsCategoriesDescription AnalyticsCategories { get; }

        // PORTED_RVA: 0x578834c
        public HashSet<string> AggregatedAnalyticsLocations { get; }

        // PORTED_RVA: 0x5788354
        public Dictionary<string, string> ReputationItemConverters { get; }

        // PORTED_RVA: 0x578835c
        public HashSet<string> SwampRegionStatsLocations { get; }

        // PORTED_RVA: 0x5788364
        public LaboratoryStatsAnalyticsDescription LaboratoryStats { get; }

        // PORTED_RVA: 0x578836c
        public RadioDefenceStatsAnalyticsDescription RadioDefenceStats { get; }

        // PORTED_RVA: 0x5788374
        public HashSet<string> SendDragBoxOnBikeWhenLeaveLocation { get; }

        // PORTED_RVA: 0x578837c
        public RaidStartAnalyticsDescription RaidStart { get; }

        // PORTED_RVA: 0x5788384
        public RaidStatsAnalyticsDescription RaidStats { get; }

        // PORTED_RVA: 0x578838c
        public LocationCompleteAnalyticsDescription LocationComplete { get; }

        // PORTED_RVA: 0x5788394
        public HashSet<string> CompanionStripes { get; }

        // PORTED_RVA: 0x578839c
        public AnalyticsDescription(IDictionary<string, object> descrNode)
            : base("analytics", descrNode)
        {
            Triggers = CreateDescriptions<LocationTriggerAnalyticsDescription>(descrNode.GetNode("triggers"));
            GlobalMapLocationAliases = descrNode.TryGetDictionary("global_map_location_labels");

            foreach (IDictionary<string, object> observerNode in descrNode.GetNodeList("client_resources_observer_list"))
            {
                ClientResourcesObserverList.Add(new ClientResourceAnalyticsObserverDescription(observerNode));
            }

            IgnoredCategories = descrNode.GetStringList("ignored_categories");
            AggregatedAnalyticsLocations = descrNode.GetHashSetString("aggregated_analytics_locations");
            ReputationItemConverters = descrNode.TryGetDictionary("reputation_item_converters") ?? new Dictionary<string, string>();
            SwampRegionStatsLocations = descrNode.GetHashSetString("swamp_region_stats_locations");
            LaboratoryStats = new LaboratoryStatsAnalyticsDescription(descrNode.TryGetNode("laboratory_stats"));
            RadioDefenceStats = new RadioDefenceStatsAnalyticsDescription(descrNode.TryGetNode("radio_defence_stats"));
            SendDragBoxOnBikeWhenLeaveLocation = descrNode.GetHashSetString("send_drag_box_on_bike_when_leave_location");
            RaidStart = new RaidStartAnalyticsDescription(descrNode.TryGetNode("halloween_26_raid_start"));
            RaidStats = new RaidStatsAnalyticsDescription(descrNode.TryGetNode("halloween_26_raid_stats"));
            LocationComplete = new LocationCompleteAnalyticsDescription(descrNode.TryGetNode("location_complete"));
            CompanionStripes = descrNode.GetHashSetString("companion_stripes");
            AnalyticsCategories = new AnalyticsCategoriesDescription(descrNode.GetNode("analytics_categories"));
        }

        // PORTED_RVA: 0x578084c
        public bool TryGetLocationTriggerAnalyticsData(Player player, string locationId, string triggerId, out (string, int) data)
        {
            if (Triggers.TryGetValue(locationId, out LocationTriggerAnalyticsDescription triggerDescription) &&
                triggerDescription.Triggers.Contains(triggerId))
            {
                double amount = triggerDescription.HardModeAmount.Generate(player, player.Context.Arguments);
                data = (triggerDescription.AnalyticsCategory, (int)amount);
                return true;
            }

            data = (string.Empty, 0);
            return false;
        }

        // PORTED_RVA: 0x57736b4
        public bool TryGetQuestAnalyticsCategory(string questId, out string category)
        {
            category = string.Empty;
            if (AnalyticsCategories.QuestsCategories.TryGetValue(questId, out string result))
            {
                category = result;
                return true;
            }

            return false;
        }
    }
}
