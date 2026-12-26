// PORTED_CLASS: Assets.Core.Models.Companions.CompanionBlackboard
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;
using UnityEngine;

namespace Assets.Core.Models.Companions
{
    public static class CompanionBlackboard
    {
        public const string CompanionIdKey = "companion_id";
        public const string HasBodyKey = "has_body";
        public const string ModeKey = "mode";
        public const string ExhaustedKey = "exhausted";
        public const string SkillKeyPrefix = "skill_";
        public const string PartyWeaponKey = "party_weapon";
        public const string CommandKey = "command";
        public const string CommandProducerKey = "command_producer";
        public const string CommandHasPositionKey = "command_has_position";
        public const string CommandPositionKey = "command_position";
        public const string CommandTargetKey = "command_target";
        public const string CommandRangeKey = "command_range";
        public const string CampActivityKey = "activity";
        public const string CampCenterKey = "camp_center";
        public const string CampContactKey = "contact";
        public const string CampContactGreeted = "greeted";
        public const string CampPoseKey = "pose";
        public const string CampSeatedKey = "seated";

        // PORTED_RVA: 0x608c314
        public static Dictionary<string, object> BuildDefaultState(CompanionDescription description)
        {
            return new Dictionary<string, object>
            {
                [CompanionIdKey] = description.Id,
                [HasBodyKey] = false,
                [ModeKey] = description.DefaultMode,
                [ExhaustedKey] = false,
                [CommandKey] = string.Empty,
                [CommandHasPositionKey] = false,
                [CommandPositionKey] = Vector3.zero,
                [CommandTargetKey] = string.Empty,
                [CommandRangeKey] = 0f
            };
        }

        // PORTED_RVA: 0x608c5dc
        public static bool IsDeclared(IProducerDescription brain, string key)
        {
            return brain?.Blackboard != null && brain.Blackboard.ContainsKey(key);
        }

        // PORTED_RVA: 0x608c76c
        public static Dictionary<string, object> BuildDefaultCampState(CompanionDescription description)
        {
            return new Dictionary<string, object>
            {
                [CompanionIdKey] = description.Id,
                [CampActivityKey] = string.Empty,
                [CampCenterKey] = Vector3.zero
            };
        }
    }
}
