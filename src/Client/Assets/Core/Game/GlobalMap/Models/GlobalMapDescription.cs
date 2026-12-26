// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models
{
    public class GlobalMapDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x483efa4
        public global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount SecondsPerEnergy { get; }

        // PORTED_RVA: 0x483efac
        public string AutoPassingPlayerInventory { get; }

        // PORTED_RVA: 0x483efb4
        public global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.GlobalMapActionsDescription GlobalMapActions { get; }

        // PORTED_RVA: 0x483efbc
        public global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Models.CodeLocations.CodeLocationDescription> CodeLocations { get; }

        // PORTED_RVA: 0x483efc4
        public global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount MinSpeed { get; }

        // PORTED_RVA: 0x483efcc
        public float MaxSpeed { get; }

        // PORTED_RVA: 0x483efd4
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.HashSet<string>> EventGroups { get; }

        // PORTED_RVA: 0x483efdc
        public global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.IGlobalMapEventDescription> Events { get; }

        // PORTED_RVA: 0x483efe4
        public global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription> Locations { get; }

        // PORTED_RVA: 0x483efec
        public global::System.Collections.Generic.List<global::Assets.Core.Models.RaidLocations.RaidLocationsCategoryDescription> RaidLocationsCategories { get; }

        // PORTED_RVA: 0x483eff4
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward EnterAnyLocationReward { get; }

        // PORTED_RVA: 0x483effc
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward LeaveLocationReward { get; }

        // PORTED_RVA: 0x483f004
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward InitReward { get; }

        // PORTED_RVA: 0x483f00c
        public global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapPointsDescription MapPoints { get; }

        // PORTED_RVA: 0x483f014
        public string Random { get; }

        // PORTED_RVA: 0x483f01c
        public GlobalMapDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MinSpeed = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount>(descrNode.GetValue("min_speed", (object)0));
            MaxSpeed = descrNode.GetFloat("max_speed", 0f);
            SecondsPerEnergy = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount>(descrNode.GetNode("seconds_per_energy"));
            EventGroups = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.HashSet<string>>();
            global::System.Collections.Generic.IDictionary<string, object> eventGroupsNode = descrNode.GetNode("event_groups");
            foreach (string key in eventGroupsNode.Keys)
            {
                global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
                foreach (string item in eventGroupsNode.GetStringList(key))
                {
                    hashSet.Add(item);
                }
                EventGroups.Add(key, hashSet);
            }
            Events = BuildTypedDictionaryDescription<global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.IGlobalMapEventDescription>(descrNode.GetNode("events"));
            Locations = BuildTypedDictionaryDescription<global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription>(descrNode.GetNode("locations"));
            CodeLocations = BuildDictionaryDescription<global::Assets.Core.Models.CodeLocations.CodeLocationDescription>(descrNode.GetNode("code_locations"));
            RaidLocationsCategories = new global::System.Collections.Generic.List<global::Assets.Core.Models.RaidLocations.RaidLocationsCategoryDescription>();
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IDictionary<string, object>> categories = descrNode.GetNodeList("raid_locations_categories");
            for (int i = 0; i < categories.Count; i++)
            {
                RaidLocationsCategories.Add(new global::Assets.Core.Models.RaidLocations.RaidLocationsCategoryDescription(categories[i]));
            }
            EnterAnyLocationReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(descrNode.TryGetNode("enter_any_location_reward"));
            LeaveLocationReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(descrNode.TryGetNode("leave_location_reward"));
            InitReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(descrNode.TryGetNode("init_reward"));
            MapPoints = new global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapPointsDescription(descrNode.GetNode("map_points"));
            Random = descrNode.GetString("random", "");
            AutoPassingPlayerInventory = descrNode.GetString("auto_passing_player_inventory", "");
            GlobalMapActions = new global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.GlobalMapActionsDescription(descrNode.GetNode("global_map_actions"));
        }
    }
}
