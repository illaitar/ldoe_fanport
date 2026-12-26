// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioStates.RadioDefenceDifficultyDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Radio.RadioStates
{
    public sealed class RadioDefenceDifficultyDescription
    {
        // PORTED_RVA: 0x4ed3354
        public int Level { get; }

        // PORTED_RVA: 0x4ed335c
        public string NameTerm { get; }

        // PORTED_RVA: 0x4ed3364
        public string ProducerId { get; }

        // PORTED_RVA: 0x4ed336c
        public string VictoryLootId { get; }

        // PORTED_RVA: 0x4ed3374
        public string DefeatLootId { get; }

        // PORTED_RVA: 0x4ed337c
        public string ProgressRewardId { get; }

        // PORTED_RVA: 0x4ed3384
        public string StartActionId { get; }

        // PORTED_RVA: 0x4ed338c
        public int RecommendedPower { get; }

        // PORTED_RVA: 0x4ed3394
        public string FirstVictoryLootId { get; }

        // PORTED_RVA: 0x4ed339c
        public int Duration { get; }

        // PORTED_RVA: 0x4ed33a4
        public RadioDefenceDifficultyDescription(int level, IDictionary<string, object> descrNode)
        {
            Level = level;
            NameTerm = descrNode.GetString("name", string.Empty);
            ProducerId = descrNode.GetString("producer_id", string.Empty);
            VictoryLootId = descrNode.GetString("victory_loot", string.Empty);
            DefeatLootId = descrNode.GetString("defeat_loot", string.Empty);
            ProgressRewardId = descrNode.GetString("progress_reward", string.Empty);
            StartActionId = descrNode.GetString("start_action", string.Empty);
            RecommendedPower = descrNode.GetInt("recommended_power", 0);
            FirstVictoryLootId = descrNode.GetString("first_victory_loot", string.Empty);
            Duration = descrNode.GetInt("duration", 0);
        }
    }
}
