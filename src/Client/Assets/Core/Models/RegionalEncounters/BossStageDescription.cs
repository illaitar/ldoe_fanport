// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.BossStageDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class BossStageDescription : Description.Description
    {
        // PORTED_RVA: 0x5dffc48
        public string Location { get; }

        // PORTED_RVA: 0x5dffc50
        public string Quest { get; }

        // PORTED_RVA: 0x5dffc58
        public string BossName { get; }

        // PORTED_RVA: 0x5dffc60
        public string BossDescription { get; }

        // PORTED_RVA: 0x5dffc68
        public string BossIcon { get; }

        // PORTED_RVA: 0x5dffc70
        public string LockedBossStateTerm { get; }

        // PORTED_RVA: 0x5dffc78
        public string KilledBossStateTerm { get; }

        // PORTED_RVA: 0x5dffc80
        public string GlobalMapPointPoolItemId { get; }

        // PORTED_RVA: 0x5dffc88
        public string GlobalEventPointerPoolItemId { get; }

        // PORTED_RVA: 0x5dffc90
        public IEndOfCycleLocalTimerDurationDescription EndOfCycleLocalTimerDuration { get; }

        // PORTED_RVA: 0x5dffc98
        public double AdditionalResourceAmount { get; }

        // PORTED_RVA: 0x5dffca0
        public string EndOfCycleLocalTimerId { get; }

        // PORTED_RVA: 0x5dffca8
        public RegionDescription Region { get; }

        // PORTED_RVA: 0x5dff8d0
        public BossStageDescription(string id, IDictionary<string, object> descrNode, RegionDescription region)
            : base(id, descrNode)
        {
            Location = descrNode.GetString("location", string.Empty);
            Quest = descrNode.GetString("quest", string.Empty);
            BossName = descrNode.GetString("boss_name", string.Empty);
            BossDescription = descrNode.GetString("boss_description", string.Empty);
            BossIcon = descrNode.GetString("boss_icon", string.Empty);
            LockedBossStateTerm = descrNode.GetString("locked_boss_state_term", "earn_boss_points_gm_label");
            KilledBossStateTerm = descrNode.GetString("killed_boss_state_term", string.Empty);
            GlobalMapPointPoolItemId = descrNode.GetString("global_map_point_pool_item_id", string.Empty);
            GlobalEventPointerPoolItemId = descrNode.GetString("global_event_pointer_pool_item_id", string.Empty);
            EndOfCycleLocalTimerDuration = CreateEndOfCycleLocalTimerDuration(descrNode);
            AdditionalResourceAmount = descrNode.GetDouble("additional_resource_amount");
            EndOfCycleLocalTimerId = $"{region.Id}_end_of_cycle_timer";
            Region = region;
        }

        // PORTED_RVA: 0x5dffcb0
        private static IEndOfCycleLocalTimerDurationDescription CreateEndOfCycleLocalTimerDuration(IDictionary<string, object> descrNode)
        {
            if (!descrNode.ContainsKey("end_of_cycle_local_timer_duration"))
            {
                return null;
            }

            return BuildTypedDescription<IEndOfCycleLocalTimerDurationDescription>(descrNode.GetNode("end_of_cycle_local_timer_duration"));
        }

        // PORTED_RVA: 0x5dffdac
        public bool TryGetAdditionalResourceRewardInfo(out SingleRewardInfo additionalResourceRewardInfo)
        {
            additionalResourceRewardInfo = null;
            if (AdditionalResourceAmount == 0.0)
            {
                return false;
            }

            if (!Region.TryGetAdditionalResourceView(out ResourceViewDescription resourceView))
            {
                return false;
            }

            additionalResourceRewardInfo = new SingleRewardInfo(
                resourceView.Id,
                resourceView.Icon,
                AdditionalResourceAmount,
                resourceView.Name,
                resourceView.Description,
                resourceView.Material);
            return true;
        }
    }
}
