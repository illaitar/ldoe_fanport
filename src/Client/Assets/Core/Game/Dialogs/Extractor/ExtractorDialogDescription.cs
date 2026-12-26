// PORTED_CLASS: Assets.Core.Game.Dialogs.Extractor.ExtractorDialogDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Extractor
{
    public class ExtractorDialogDescription : Description
    {
        // PORTED_RVA: 0x517ebc8
        // PORTED_RVA: 0x517ebd0
        public string ExtractorName { get; private set; }

        // PORTED_RVA: 0x517ebd8
        // PORTED_RVA: 0x517ebe0
        public string ProducerId { get; private set; }

        // PORTED_RVA: 0x517ebe8
        // PORTED_RVA: 0x517ebf0
        public string TutorialId { get; private set; }

        // PORTED_RVA: 0x517ebf8
        // PORTED_RVA: 0x517ec00
        public string SyncResource { get; private set; }

        // PORTED_RVA: 0x517ec08
        // PORTED_RVA: 0x517ec10
        public string UpgradeLevelPlayerResource { get; private set; }

        // PORTED_RVA: 0x517ec18
        // PORTED_RVA: 0x517ec20
        public string RefreshExtractorActionId { get; private set; }

        // PORTED_RVA: 0x517ec28
        // PORTED_RVA: 0x517ec30
        public string UpgradeDialogContentViewId { get; private set; }

        // PORTED_RVA: 0x517ec38
        // PORTED_RVA: 0x517ec40
        public string RefreshDialogContentViewId { get; private set; }

        // PORTED_RVA: 0x517ec48
        // PORTED_RVA: 0x517ec50
        public string LevelTerm { get; private set; }

        // PORTED_RVA: 0x517ec58
        // PORTED_RVA: 0x517ec60
        public string ReputationConverterId { get; private set; }

        // PORTED_RVA: 0x517ec68
        // PORTED_RVA: 0x517ec70
        public string ReputationIconId { get; private set; }

        // PORTED_RVA: 0x517ec78
        // PORTED_RVA: 0x517ec80
        public int RewardsReputationState { get; private set; }

        // PORTED_RVA: 0x517ec88
        // PORTED_RVA: 0x517ec90
        public int RewardsStarState { get; private set; }

        // PORTED_RVA: 0x517ec98
        // PORTED_RVA: 0x517eca0
        public List<ExtractorDifficultyDescription> Difficulties { get; private set; }

        // PORTED_RVA: 0x517eca8
        // PORTED_RVA: 0x517ecb0
        public string AnalyticsCategory { get; private set; }

        // PORTED_RVA: 0x517c9a8
        public ExtractorDialogDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Difficulties = new List<ExtractorDifficultyDescription>();
            ExtractorName = descrNode.GetString("extractor_name", string.Empty);
            ProducerId = descrNode.GetString("producer_id", string.Empty);
            TutorialId = descrNode.GetString("tutorial_id", string.Empty);
            SyncResource = descrNode.GetString("sync_resource", string.Empty);
            UpgradeLevelPlayerResource = descrNode.GetString("upgrade_level_player_resource", string.Empty);
            RefreshExtractorActionId = descrNode.GetString("refresh_extractor_action_id", string.Empty);
            UpgradeDialogContentViewId = descrNode.GetString("upgrade_dialog_content_view_id", string.Empty);
            RefreshDialogContentViewId = descrNode.GetString("refresh_dialog_content_view_id", string.Empty);
            LevelTerm = descrNode.GetString("level_term", string.Empty);
            ReputationConverterId = descrNode.GetString("reputation_converter_id", string.Empty);
            ReputationIconId = descrNode.GetString("reputation_icon_id", string.Empty);
            RewardsReputationState = descrNode.GetInt("rewards_reputation_state", 1);
            RewardsStarState = descrNode.GetInt("rewards_star_state", -1);
            AnalyticsCategory = descrNode.GetString("analytics_category", "extractor");

            int level = 0;
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("difficulty_list"))
            {
                Difficulties.Add(new ExtractorDifficultyDescription(level, node));
                level++;
            }
        }
    }
}
