// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models
{
    public class GlobalMapLocationDescription : global::Assets.Core.Models.Description.TypedDescription
    {
        // PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription/LazyLocationList
        private sealed class LazyLocationList : global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Models.Location.LocationDescription>, global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.Location.LocationDescription>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IReadOnlyCollection<global::Assets.Core.Models.Location.LocationDescription>
        {
            private readonly string[] _levelIds;
            private readonly global::Assets.Core.Models.Location.LocationDescription[] _cache;

            public int Count
            {
                // PORTED_RVA: 0x48422d0
                get => _levelIds.Length;
            }

            public global::Assets.Core.Models.Location.LocationDescription this[int index]
            {
                // PORTED_RVA: 0x48422e8
                get
                {
                    if ((uint)index >= (uint)_levelIds.Length)
                    {
                        throw new global::System.ArgumentOutOfRangeException("index");
                    }
                    global::Assets.Core.Models.Location.LocationDescription cached = _cache[index];
                    if (cached != null)
                    {
                        return cached;
                    }
                    global::Assets.Core.Models.Location.LocationDescription description = global::Client.Models.References.References.Instance.Locations[_levelIds[index]];
                    _cache[index] = description;
                    return description;
                }
            }

            // PORTED_RVA: 0x48415c4
            public LazyLocationList(string[] levelIds)
            {
                if (levelIds == null || levelIds.Length == 0)
                {
                    _levelIds = global::System.Array.Empty<string>();
                    _cache = global::System.Array.Empty<global::Assets.Core.Models.Location.LocationDescription>();
                }
                else
                {
                    _levelIds = levelIds;
                    _cache = new global::Assets.Core.Models.Location.LocationDescription[levelIds.Length];
                }
            }

            // PORTED_RVA: 0x48424c4
            public global::System.Collections.Generic.IEnumerator<global::Assets.Core.Models.Location.LocationDescription> GetEnumerator()
            {
                for (int i = 0; i < _levelIds.Length; i++)
                {
                    yield return this[i];
                }
            }

            // PORTED_RVA: 0x4842558
            global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }
        }

        // PORTED_RVA: 0x4842184
        private static readonly global::System.Collections.Generic.Dictionary<string, object> PriceDefault = new global::System.Collections.Generic.Dictionary<string, object>
        {
            { "type", "free" },
        };

        private static readonly global::System.Collections.Generic.Dictionary<string, object> RewardDefault = new global::System.Collections.Generic.Dictionary<string, object>
        {
            { "type", "empty" },
        };

        private readonly string[] _levelIds;

        // PORTED_RVA: 0x483ffe4
        public string AutoPassSyncAction { get; }

        // PORTED_RVA: 0x483ffec
        public string AutoPassByAdsAction { get; }

        // PORTED_RVA: 0x483fff4
        public string AttemptsByAdsResourceId { get; }

        // PORTED_RVA: 0x483fffc
        public int AutopassingByAdsDailyLimit { get; }

        // PORTED_RVA: 0x4840004
        public string RefreshSyncAction { get; }

        // PORTED_RVA: 0x484000c
        public string RefreshAttemptsResource { get; }

        // PORTED_RVA: 0x4840014
        public string LevelAmountId { get; }

        // PORTED_RVA: 0x484001c
        public bool UseLevelAmountOnlyFirstEnter { get; }

        // PORTED_RVA: 0x4840024
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement WalkRequirement { get; }

        // PORTED_RVA: 0x484002c
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement RunRequirement { get; }

        // PORTED_RVA: 0x4840034
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement RideRequirement { get; }

        // PORTED_RVA: 0x484003c
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward StartWalkPlayerReward { get; }

        // PORTED_RVA: 0x4840044
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward EscapePlayerReward { get; }

        // PORTED_RVA: 0x484004c
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward EnterReward { get; }

        // PORTED_RVA: 0x4840054
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward LeaveReward { get; }

        // PORTED_RVA: 0x484005c
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward EnterLocationReward { get; }

        // PORTED_RVA: 0x4840064
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward LeaveLocationReward { get; }

        // PORTED_RVA: 0x484006c
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward LocationLoadedReward { get; }

        // PORTED_RVA: 0x4840074
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward ArrivedReward { get; }

        // PORTED_RVA: 0x484007c
        public global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationRequirementsDescription Requirements { get; }

        // PORTED_RVA: 0x4840084
        public bool ShowEventName { get; }

        // PORTED_RVA: 0x484008c
        public bool ReloadLevelsOnEventSpawn { get; }

        // PORTED_RVA: 0x4840094
        public string CodeLocation { get; }

        // PORTED_RVA: 0x484009c
        public string EnterAction { get; }

        // PORTED_RVA: 0x48400a4
        public string BeforeEnterRewardId { get; }

        // PORTED_RVA: 0x48400ac
        public string NotifyContentId { get; }

        // PORTED_RVA: 0x48400b4
        public int PointId { get; }

        // PORTED_RVA: 0x48400bc
        public string UpdateAutoActionId { get; }

        // PORTED_RVA: 0x48400c4
        public global::System.Collections.Generic.List<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward> LocationGuaranteedRewards { get; }

        // PORTED_RVA: 0x48400cc
        public global::System.Collections.Generic.List<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward> LocationOptionalRewards { get; }

        // PORTED_RVA: 0x48400d4
        public string DefaultDescription { get; }

        // PORTED_RVA: 0x48400dc
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward OpenItemsDropListReward { get; }

        // PORTED_RVA: 0x48400e4
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement UseFreeRunRequirement { get; } = new global::Assets.Core.Models.DomainSpecificLanguage.Requirement.FalseRequirement(EmptyRaw.Default);

        // PORTED_RVA: 0x48400ec
        public global::System.Collections.Generic.Dictionary<string, int> LevelAssociations { get; }

        // PORTED_RVA: 0x48400f4
        public global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Models.Location.LocationDescription> Levels { get; }

        public global::System.Collections.Generic.IReadOnlyList<string> LevelIds
        {
            // PORTED_RVA: 0x48400fc
            get => _levelIds;
        }

        // PORTED_RVA: 0x4840104
        public global::Assets.Core.Game.GlobalMap.Models.SyncPriceButtonDescription SyncPriceButton { get; }

        // PORTED_RVA: 0x484010c
        public global::Assets.Core.Models.GlobalMapMovementModel.ServerIntegration.IServerLocationAdapter ServerLocationAdapter { get; }

        // PORTED_RVA: 0x4840114
        public GlobalMapLocationDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Requirements = new global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationRequirementsDescription(descrNode.TryGetNode("requirements"));
            WalkRequirement = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(descrNode.TryGetNode("walk_requirement"));
            RunRequirement = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(descrNode.TryGetNode("run_requirement"));
            global::System.Collections.Generic.IDictionary<string, object> rideReqNode = descrNode.TryGetNode("ride_requirement");
            RideRequirement = rideReqNode.Count > 0
                ? BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(rideReqNode)
                : RunRequirement;
            StartWalkPlayerReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(descrNode.TryGetNode("start_walk_player_reward"));
            EscapePlayerReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(descrNode.TryGetNode("escape_player_reward", RewardDefault));
            EnterReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(descrNode.TryGetNode("enter_reward", RewardDefault));
            LeaveReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(descrNode.TryGetNode("leave_reward", RewardDefault));
            OpenItemsDropListReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(descrNode.TryGetNode("open_items_drop_list_reward", RewardDefault));
            EnterLocationReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(descrNode.TryGetNode("enter_location_reward"));
            LeaveLocationReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(descrNode.TryGetNode("leave_location_reward"));
            ArrivedReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(descrNode.TryGetNode("arrived_reward"));
            global::System.Collections.Generic.IDictionary<string, object> locationLoadedRewardNode = descrNode.TryGetNode("location_loaded_reward");
            if (locationLoadedRewardNode.Count == 0)
            {
                locationLoadedRewardNode["type"] = "empty";
            }
            LocationLoadedReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(locationLoadedRewardNode);
            global::System.Collections.Generic.List<string> levelsList = descrNode.GetStringList("levels");
            if (levelsList.Count == 0)
            {
                _levelIds = global::System.Array.Empty<string>();
            }
            else
            {
                _levelIds = new string[levelsList.Count];
                for (int i = 0; i < levelsList.Count; i++)
                {
                    _levelIds[i] = levelsList[i];
                }
            }
            Levels = new LazyLocationList(_levelIds);
            LevelAssociations = new global::System.Collections.Generic.Dictionary<string, int>();
            global::System.Collections.Generic.IDictionary<string, object> levelAssociationsNode = descrNode.TryGetNode("level_associations");
            foreach (global::System.Collections.Generic.KeyValuePair<string, object> pair in levelAssociationsNode)
            {
                LevelAssociations[pair.Key] = levelAssociationsNode.GetInt(pair.Key, 0);
            }
            CodeLocation = descrNode.GetString("code_location", "");
            ShowEventName = descrNode.GetBool("show_event_name", false);
            ReloadLevelsOnEventSpawn = descrNode.GetBool("reload_levels_on_event_spawn", true);
            EnterAction = descrNode.GetString("enter_action", "default");
            BeforeEnterRewardId = descrNode.GetString("before_enter_reward_id", "");
            LevelAmountId = descrNode.GetString("level_amount_id", "");
            UseLevelAmountOnlyFirstEnter = descrNode.GetBool("use_level_amount_only_first_enter", true);
            NotifyContentId = descrNode.GetString("notify_content_id", "");
            PointId = descrNode.GetInt("point_id", 0);
            UpdateAutoActionId = descrNode.GetString("update_auto_action_id", "");
            AutoPassSyncAction = descrNode.GetString("auto_pass_sync_action", "");
            AutoPassByAdsAction = descrNode.GetString("auto_pass_by_ads_action", "");
            AttemptsByAdsResourceId = descrNode.GetString("attempts_by_ads_resource_id", "autopassing_by_ads_reset_timer");
            AutopassingByAdsDailyLimit = descrNode.GetInt("autopassing_by_ads_daily_limit", 1);
            RefreshSyncAction = descrNode.GetString("refresh_sync_action", "");
            RefreshAttemptsResource = descrNode.GetString("refresh_attempts_resource", "");
            LocationGuaranteedRewards = GetLocationRewards("location_guaranteed_rewards", descrNode);
            LocationOptionalRewards = GetLocationRewards("location_optional_rewards", descrNode);
            DefaultDescription = descrNode.GetString("default_description", "");
            if (descrNode.ContainsKey("use_free_run_requirement"))
            {
                UseFreeRunRequirement = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(descrNode.TryGetNode("use_free_run_requirement"));
            }
            SyncPriceButton = TryCreateSyncPriceButton(descrNode);
            ServerLocationAdapter = BuildServerAdapter(descrNode);
        }

        // PORTED_RVA: 0x4841be0
        private static global::Assets.Core.Game.GlobalMap.Models.SyncPriceButtonDescription TryCreateSyncPriceButton(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            if (!descrNode.ContainsKey("sync_price_button"))
            {
                return null;
            }
            return new global::Assets.Core.Game.GlobalMap.Models.SyncPriceButtonDescription("sync_price_button", descrNode.GetNode("sync_price_button"));
        }

        // PORTED_RVA: 0x4841734
        private static global::System.Collections.Generic.List<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward> GetLocationRewards(string key, global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            if (!descrNode.ContainsKey(key))
            {
                return new global::System.Collections.Generic.List<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(0);
            }
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IDictionary<string, object>> nodeList = descrNode.GetNodeList(key);
            global::System.Collections.Generic.List<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward> result = new global::System.Collections.Generic.List<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(nodeList.Count);
            foreach (global::System.Collections.Generic.IDictionary<string, object> node in nodeList)
            {
                result.Add(BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(node));
            }
            return result;
        }

        // PORTED_RVA: 0x4841cf4
        private global::Assets.Core.Models.GlobalMapMovementModel.ServerIntegration.IServerLocationAdapter BuildServerAdapter(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            if (descrNode.TryGetNode("server_adapter").GetString("type", "") == "coop")
            {
                return new global::Assets.Core.Models.GlobalMapMovementModel.ServerIntegration.CoopServerLocationAdapter(Id, 15);
            }
            return global::Assets.Core.Models.GlobalMapMovementModel.ServerIntegration.VoidServerLocationAdapter.Instance;
        }
    }
}
