// PORTED_CLASS: Assets.Core.Game.Dialogs.Extractor.ExtractorDifficultyDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.Extractor
{
    public class ExtractorDifficultyDescription
    {
        // PORTED_RVA: 0x517efac
        // PORTED_RVA: 0x517efb4
        public string Name { get; private set; }

        // PORTED_RVA: 0x517efbc
        // PORTED_RVA: 0x517efc4
        public string Description { get; private set; }

        // PORTED_RVA: 0x517efcc
        // PORTED_RVA: 0x517efd4
        public int DifficultyLevel { get; private set; }

        // PORTED_RVA: 0x517efdc
        // PORTED_RVA: 0x517efe4
        public int WorkTime { get; private set; }

        // PORTED_RVA: 0x517efec
        // PORTED_RVA: 0x517eff4
        public string UpgradeAction { get; private set; }

        // PORTED_RVA: 0x517effc
        // PORTED_RVA: 0x517f004
        public IReward ShowReward { get; private set; }

        // PORTED_RVA: 0x517ecb8
        public ExtractorDifficultyDescription(int difficultyLevel, IDictionary<string, object> descrNode)
        {
            DifficultyLevel = difficultyLevel;
            Name = descrNode.GetString("name", string.Empty);
            Description = descrNode.GetString("description", string.Empty);
            WorkTime = descrNode.GetInt("work_time", 0);
            UpgradeAction = descrNode.GetString("upgrade_action", string.Empty);
            IDictionary<string, object> rewardNode = descrNode.TryGetNode("show_reward");
            ShowReward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", string.Empty), rewardNode);
        }
    }
}
