// PORTED_CLASS: Assets.Core.Manager.AppsFlyerRulesDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Manager
{
    public sealed class AppsFlyerRulesDescription
    {
        private readonly HashSet<int> _desiredHeroLevels;
        private readonly HashSet<string> _desiredTrophyRoadIds;

        // PORTED_RVA: 0x578c258
        public AppsFlyerRulesDescription(IDictionary<string, object> descrNode)
        {
            _desiredHeroLevels = descrNode.GetHashSet<int>("desired_hero_levels");
            _desiredTrophyRoadIds = descrNode.GetHashSetString("desired_trophy_road_ids");
        }

        // PORTED_RVA: 0x578c31c
        public bool IsHeroLevelDesired(int level)
        {
            return _desiredHeroLevels.Contains(level);
        }

        // PORTED_RVA: 0x578c374
        public bool IsTrophyRoadChapterIdDesired(string chapterId)
        {
            return _desiredTrophyRoadIds.Contains(chapterId);
        }

        // PORTED_RVA: 0x578c3cc
        public bool IsTrophyRoadQuestIdValid(string questId)
        {
            return _desiredTrophyRoadIds.Contains(questId);
        }

        // PORTED_RVA: 0x578c424
        public bool IsTrophyRoadQuestTaskIdsValid(string questId, string taskId)
        {
            return _desiredTrophyRoadIds.Contains(questId + "." + taskId);
        }
    }
}
