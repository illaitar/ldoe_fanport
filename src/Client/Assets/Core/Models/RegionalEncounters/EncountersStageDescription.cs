// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.EncountersStageDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Either;
using Models.Model.GlobalTimers;
using Models.Unit;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class EncountersStageDescription : Description.Description
    {
        public enum CompletedEncountersCooldownUnit
        {
            OnePeriod = 0,
            OneCycle = 1,
        }

        public enum PeriodCompletionChecker
        {
            BossPoints = 0,
            Infinite = 1,
        }

        public const int OneCycleCompletedEncountersCooldown = -1;
        private const string EncounterLifetimeKey = "encounter_lifetime";

        // PORTED_RVA: 0x5e005dc
        public int MinPeriodsCountInCycle { get; }

        // PORTED_RVA: 0x5e005e4
        public int MaxBossPointsPerPeriod { get; }

        // PORTED_RVA: 0x5e005ec
        public int ConcurrentlyEncountersLimit { get; }

        // PORTED_RVA: 0x5e005f4
        public string BossPointsIcon { get; }

        // PORTED_RVA: 0x5e005fc
        public string BossPointsSmallIcon { get; }

        // PORTED_RVA: 0x5e00604
        public string BossPointsName { get; }

        // PORTED_RVA: 0x5e0060c
        public string BossPointsDescription { get; }

        // PORTED_RVA: 0x5e00614
        public string GlobalMapPointPoolItemId { get; }

        // PORTED_RVA: 0x5e0061c
        public string GlobalEventPointerPoolItemId { get; }

        // PORTED_RVA: 0x5e00624
        public bool ShowBossPoints { get; }

        // PORTED_RVA: 0x5e0062c
        public string EncountersResetGlobalTimerId { get; }

        // PORTED_RVA: 0x5e00634
        public string EncountersResetTimerBodyTerm { get; }

        // PORTED_RVA: 0x5e0063c
        public EncounterLifetimeDescription EncounterLifetime { get; }

        // PORTED_RVA: 0x5e00644
        public PeriodCompletionChecker DefaultPeriodCompletionChecker { get; }

        // PORTED_RVA: 0x5e0064c
        public EncountersProviderDescription EncountersProvider { get; }

        // PORTED_RVA: 0x5e00654
        public Descriptions<RegionalEncounterInfoDescription> EncountersInfo { get; }

        // PORTED_RVA: 0x5e0065c
        public IDictionary<string, HashSet<string>> EncountersExclusionGroups { get; }

        // PORTED_RVA: 0x5e00664
        public IDictionary<string, int> CompletedEncountersCooldownsInPeriods { get; }

        // PORTED_RVA: 0x5e0066c
        public Descriptions<RegionalEncounterPoolItemIdsOverrideDescription> EncountersPoolItemIdsOverrides { get; }

        // PORTED_RVA: 0x5e00674
        public CompletedEncountersCooldownUnit DefaultCompletedEncountersCooldown { get; }

        // PORTED_RVA: 0x5e0067c
        public int TargetBossPointsInCycle { get; }

        // PORTED_RVA: 0x5e00684
        public string EncountersResetObserverTimerId { get; }

        // PORTED_RVA: 0x5e0068c
        public IEither<Unit, string> OptionalEncountersResetGlobalTimerId { get; }

        // PORTED_RVA: 0x5e00694
        public RegionDescription Region { get; }

        public bool HasEncounterLifetime
        {
            // PORTED_RVA: 0x5e0069c
            get => EncounterLifetime != null;
        }

        // PORTED_RVA: 0x5dff208
        // PORTED_RVA: 0x5e01eec
        public EncountersStageDescription(string id, IDictionary<string, object> descrNode, RegionDescription region)
            : base(id, descrNode)
        {
            MinPeriodsCountInCycle = descrNode.GetInt("min_periods_count_in_cycle");
            MaxBossPointsPerPeriod = descrNode.GetInt("max_boss_points_per_period");
            ConcurrentlyEncountersLimit = descrNode.GetInt("concurrently_encounters_limit");
            BossPointsIcon = descrNode.GetString("boss_points_icon", string.Empty);
            BossPointsSmallIcon = descrNode.GetString("boss_points_small_icon", string.Empty);
            BossPointsName = descrNode.GetString("boss_points_name", string.Empty);
            BossPointsDescription = descrNode.GetString("boss_points_description", string.Empty);
            GlobalMapPointPoolItemId = descrNode.GetString("global_map_point_pool_item_id", string.Empty);
            GlobalEventPointerPoolItemId = descrNode.GetString("global_event_pointer_pool_item_id", string.Empty);
            ShowBossPoints = descrNode.GetBool("show_boss_points", true);
            EncountersResetGlobalTimerId = descrNode.GetString("encounters_reset_global_timer_id", string.Empty);
            EncountersResetTimerBodyTerm = descrNode.GetString("encounters_reset_timer_body_term", string.Empty);
            EncounterLifetime = CreateEncounterLifetime(descrNode);

            string checker = descrNode.GetString("default_period_completion_checker", "boss_points");
            switch (checker)
            {
                case "boss_points":
                    DefaultPeriodCompletionChecker = PeriodCompletionChecker.BossPoints;
                    break;
                case "infinite":
                    DefaultPeriodCompletionChecker = PeriodCompletionChecker.Infinite;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            EncountersProvider = CreateEncountersProvider(descrNode.GetNode("encounters_provider"), region);
            EncountersInfo = CreateDescriptions<RegionalEncounterInfoDescription>(descrNode.GetNode("encounters_info"));
            EncountersExclusionGroups = CreateEncountersExclusionGroups(descrNode.TryGetNode("encounters_exclusion_groups"));
            CompletedEncountersCooldownsInPeriods = descrNode.TryGetNode("completed_encounters_cooldowns_in_periods").ToIntDictionary();
            EncountersPoolItemIdsOverrides = CreateDescriptions(
                descrNode.TryGetNode("encounters_pool_item_ids_overrides"),
                (key, node) => new RegionalEncounterPoolItemIdsOverrideDescription(key, node));

            string cooldownUnit = descrNode.GetString("default_completed_encounters_cooldown", "one_period");
            switch (cooldownUnit)
            {
                case "one_period":
                    DefaultCompletedEncountersCooldown = CompletedEncountersCooldownUnit.OnePeriod;
                    break;
                case "one_cycle":
                    DefaultCompletedEncountersCooldown = CompletedEncountersCooldownUnit.OneCycle;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            TargetBossPointsInCycle = MaxBossPointsPerPeriod * MinPeriodsCountInCycle;
            EncountersResetObserverTimerId = $"{region.Id}_encounters_reset_timer";
            OptionalEncountersResetGlobalTimerId = EncountersResetGlobalTimerId.AsOptional();
            Region = region;
        }

        // PORTED_RVA: 0x5e00b48
        public bool TryGetBossPointsRewardInfo(string questId, out SingleRewardInfo bossPointsRewardInfo)
        {
            bossPointsRewardInfo = null;
            if (!ShowBossPoints)
            {
                return false;
            }

            bossPointsRewardInfo = new SingleRewardInfo(
                $"{questId}_boss_points",
                BossPointsIcon,
                EncountersInfo[questId].BossPoints,
                BossPointsName,
                BossPointsDescription);
            return true;
        }

        // PORTED_RVA: 0x5e00c78
        public bool TryGetAdditionalResourceRewardInfo(string questId, out SingleRewardInfo additionalResourceRewardInfo)
        {
            additionalResourceRewardInfo = null;
            double amount = EncountersInfo[questId].AdditionalResourceAmount;
            if (amount == 0.0)
            {
                return false;
            }

            if (!Region.TryGetAdditionalResourceView(out ResourceViewDescription resourceView))
            {
                return false;
            }

            additionalResourceRewardInfo = resourceView.AsSingleRewardInfo(amount);
            return true;
        }

        // PORTED_RVA: 0x5e007bc
        private EncountersProviderDescription CreateEncountersProvider(IDictionary<string, object> node, RegionDescription region)
        {
            string type = node.GetString("type", string.Empty);
            return FactoryManager.Factory.Build<EncountersProviderDescription>(type, node, region, this);
        }

        // PORTED_RVA: 0x5e00974
        // PORTED_RVA: 0x5e0202c
        private static Dictionary<string, HashSet<string>> CreateEncountersExclusionGroups(IDictionary<string, object> node)
        {
            return node.Keys.ToDictionary(key => key, node.GetHashSetString);
        }

        // PORTED_RVA: 0x5e006ac
        private static EncounterLifetimeDescription CreateEncounterLifetime(IDictionary<string, object> descrNode)
        {
            if (!descrNode.ContainsKey(EncounterLifetimeKey))
            {
                return null;
            }

            return new EncounterLifetimeDescription(descrNode.GetNode(EncounterLifetimeKey));
        }

        // PORTED_RVA: 0x5e00d80
        public IGlobalTimer GetEncountersResetTimer(EntityContext context)
        {
            if (!OptionalEncountersResetGlobalTimerId.IsRight)
            {
                return null;
            }

            return context.GlobalTimersModelView.GlobalTimers[OptionalEncountersResetGlobalTimerId.AsRight];
        }

        // PORTED_RVA: 0x5e00f38
        // PORTED_RVA: 0x5e02034
        public Dictionary<string, ValueTuple<bool, HashSet<string>>> CreateEncountersExclusionTable(GlobalMapEventsHandler globalMapEventsHandler)
        {
            Dictionary<string, ValueTuple<bool, HashSet<string>>> result = new Dictionary<string, ValueTuple<bool, HashSet<string>>>();
            foreach (HashSet<string> group in EncountersExclusionGroups.Values)
            {
                bool haveCommonPoints = globalMapEventsHandler.HaveCommonEventMapPoints(group);
                foreach (string questId in group)
                {
                    if (!result.TryGetValue(questId, out ValueTuple<bool, HashSet<string>> entry))
                    {
                        entry = new ValueTuple<bool, HashSet<string>>(haveCommonPoints, new HashSet<string>());
                        result.Add(questId, entry);
                    }

                    foreach (string otherQuestId in group.Where(q => !q.Equals(questId)))
                    {
                        entry.Item2.Add(otherQuestId);
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x5e01c30
        public int GetCompletedEncounterCooldownInPeriods(string encounterQuestId)
        {
            int defaultCooldown;
            switch (DefaultCompletedEncountersCooldown)
            {
                case CompletedEncountersCooldownUnit.OnePeriod:
                    defaultCooldown = 1;
                    break;
                case CompletedEncountersCooldownUnit.OneCycle:
                    defaultCooldown = OneCycleCompletedEncountersCooldown;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            if (!CompletedEncountersCooldownsInPeriods.TryGetValue(encounterQuestId, out int cooldown))
            {
                cooldown = defaultCooldown;
            }

            return cooldown;
        }

        // PORTED_RVA: 0x5e01d4c
        public ValueTuple<string, string> GetPoolItemIds(string encounterId)
        {
            if (!EncountersPoolItemIdsOverrides.TryGetValue(encounterId, out RegionalEncounterPoolItemIdsOverrideDescription poolOverride))
            {
                return new ValueTuple<string, string>(GlobalMapPointPoolItemId, GlobalEventPointerPoolItemId);
            }

            return new ValueTuple<string, string>(
                OverrideOrDefault(poolOverride.GlobalMapPointPoolItemId, GlobalMapPointPoolItemId),
                OverrideOrDefault(poolOverride.GlobalEventPointerPoolItemId, GlobalEventPointerPoolItemId));
        }

        // PORTED_RVA: 0x5e01e50
        private static string OverrideOrDefault(string overridePoolItemId, string defaultPoolItemId)
        {
            return string.IsNullOrEmpty(overridePoolItemId) ? defaultPoolItemId : overridePoolItemId;
        }
    }
}
