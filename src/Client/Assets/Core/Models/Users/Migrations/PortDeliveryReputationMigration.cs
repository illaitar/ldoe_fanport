// PORTED_CLASS: Assets.Core.Models.Users.Migrations.PortDeliveryReputationMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class PortDeliveryReputationMigration : Migration
    {
        private readonly string _resourceId;
        private readonly string _eventModelId;
        private readonly int _modelVersion;
        private readonly int _regularRewardsCount;
        private readonly List<double> _levelExperienceAmounts;
        private readonly double _infinityLevelExperienceAmount;

        // PORTED_RVA: 0x6005d4c
        public PortDeliveryReputationMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _resourceId = node.GetString("resource_id", "");
            _eventModelId = node.GetString("event_model_id", "");
            _modelVersion = node.GetInt("model_version", 0);
            _regularRewardsCount = node.GetInt("regular_rewards_count", 0);
            _levelExperienceAmounts = node.GetDoubleList("level_experience_amounts");
            _infinityLevelExperienceAmount = node.GetDouble("infinity_level_experience_amount", 0.0);
        }

        // PORTED_RVA: 0x6005ef8
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetOrCreateNode("player", true);
            var resourcesNode = playerNode.TryGetNode("resources");
            if (!resourcesNode.ContainsKey(_resourceId))
            {
                return;
            }

            var resourceNode = resourcesNode.GetNode(_resourceId);
            var currentLevel = resourceNode.GetInt("current_level", 0);
            var claimedRegularCount = Math.Min(Math.Max(currentLevel, 0), _regularRewardsCount);
            var claimedInfinityCount = Math.Max(0, currentLevel - _regularRewardsCount);

            var playerStorages = playerNode.GetOrCreateNode("player_storages", true);
            var eventModels = playerStorages.GetOrCreateNode("event_models", true);
            var eventModelEntry = eventModels.GetOrCreateNode(_eventModelId, true);
            eventModelEntry["version"] = _modelVersion;

            var modelNode = eventModelEntry.GetOrCreateNode("model", true);
            var claimedIndexes = new HashSet<int>(modelNode.GetIntList("claimed_regular_reward_indexes"));
            for (int i = 0; i < claimedRegularCount; i++)
            {
                claimedIndexes.Add(i);
            }

            modelNode["claimed_regular_reward_indexes"] = claimedIndexes.ToList();
            var existingInfinityCount = modelNode.GetInt("claimed_infinity_rewards_count", 0);
            modelNode["claimed_infinity_rewards_count"] = Math.Max(existingInfinityCount, claimedInfinityCount);

            FixLevelToMatchExperience(resourceNode, currentLevel);
        }

        // PORTED_RVA: 0x6006424
        private void FixLevelToMatchExperience(IDictionary<string, object> resourceNode, int currentLevel)
        {
            if (_levelExperienceAmounts.Count <= 1)
            {
                return;
            }

            var experience = resourceNode.GetDouble("experience", 0.0);
            var levelIndex = CalculateLevelIndex(experience);
            if (currentLevel < levelIndex)
            {
                resourceNode["current_level"] = levelIndex;
            }
        }

        // PORTED_RVA: 0x6006570
        private int CalculateLevelIndex(double experience)
        {
            var regularLevelsCount = _levelExperienceAmounts.Count - 1;
            for (int i = 0; i < regularLevelsCount; i++)
            {
                if (experience < _levelExperienceAmounts[i])
                {
                    return i;
                }
            }

            return CalculateInfinityLevelIndex(experience, regularLevelsCount) + regularLevelsCount;
        }

        // PORTED_RVA: 0x6006630
        private int CalculateInfinityLevelIndex(double experience, int usedLevelsCount)
        {
            if (_infinityLevelExperienceAmount <= 0.0)
            {
                return 0;
            }

            var baseExperience = _levelExperienceAmounts[usedLevelsCount - 1];
            if (experience < baseExperience)
            {
                return 0;
            }

            var delta = (experience - baseExperience) / _infinityLevelExperienceAmount;
            return double.IsPositiveInfinity(delta) ? int.MinValue : (int)delta;
        }
    }
}
