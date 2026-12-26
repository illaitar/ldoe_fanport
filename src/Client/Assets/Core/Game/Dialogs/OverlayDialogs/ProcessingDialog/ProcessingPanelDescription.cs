// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ProcessingDialog.ProcessingPanelDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Resources;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ProcessingDialog
{
    public sealed class ProcessingPanelDescription : Description
    {
        private readonly string _randomId;

        // PORTED_RVA: 0x4f79820
        public string CurrencyIcon { get; }

        // PORTED_RVA: 0x4f79828
        public string LootResourceIcon { get; }

        // PORTED_RVA: 0x4f79830
        public string BattlePassPointsRewardIcon { get; }

        // PORTED_RVA: 0x4f79838
        public string CurrencyTextTerm { get; }

        // PORTED_RVA: 0x4f79840
        public string StartButtonTerm { get; }

        // PORTED_RVA: 0x4f79848
        public IAmount ResetTSAmount { get; }

        // PORTED_RVA: 0x4f79850
        public IReward ResetTimerReward { get; }

        // PORTED_RVA: 0x4f79858
        public IResource CurrencyResource { get; }

        // PORTED_RVA: 0x4f79860
        public IAmount StartCostAmount { get; }

        // PORTED_RVA: 0x4f79868
        public IResource ExtractorUpgradeResource { get; }

        // PORTED_RVA: 0x4f79870
        public IRequirement StartButtonRequirement { get; }

        // PORTED_RVA: 0x4f79878
        public string StartRitualButtonSound { get; }

        // PORTED_RVA: 0x4f79880
        public string LevelTerm { get; }

        // PORTED_RVA: 0x4f79888
        public string CloseDialogButtonSound { get; }

        // PORTED_RVA: 0x4f79890
        public float HideAnimationTime { get; }

        // PORTED_RVA: 0x4f79898
        public IList<string> ThreatsComplexityTerm { get; }

        // PORTED_RVA: 0x4f798a0
        public IList<IReward> SiegeDifficultiesRewards { get; }

        // PORTED_RVA: 0x4f798a8
        public string ThirdResourceIcon { get; }

        // PORTED_RVA: 0x4f7c164
        public IList<ProcessingRewardDescriptionAccordingThreat> RewardsAccodringThreats { get; }

        // PORTED_RVA: 0x4f7c16c
        public IDictionary<int, string> ExtractorsInfo { get; } = new Dictionary<int, string>();

        // PORTED_RVA: 0x4f7b74c
        public IDictionary<string, RitualThreatDescription> Threats { get; } = new Dictionary<string, RitualThreatDescription>();

        // PORTED_RVA: 0x4f798b0
        private IDictionary<string, IList<string>> _threatsCombination { get; } = new Dictionary<string, IList<string>>();

        // PORTED_RVA: 0x4f798b8
        public IActionDescription StartButtonAction { get; }

        // PORTED_RVA: 0x4f798c0
        public ProcessingPanelDescription(GameManager manager, string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            string resetTsAmountId = descrNode.GetString("reset_ts_amount_id", string.Empty);
            ResetTSAmount = manager.References.Amounts[resetTsAmountId].Amount;
            string resetTimerRewardId = descrNode.GetString("reset_timer_reward_id", string.Empty);
            ResetTimerReward = manager.References.Rewards[resetTimerRewardId].Reward;
            string currencyResourceId = descrNode.GetString("currency_resource", string.Empty);
            CurrencyResource = manager.Player.Resources.Get<IResource>(currencyResourceId);
            string startButtonActionId = descrNode.GetString("start_button_action", string.Empty);
            StartButtonAction = manager.References.Actions[startButtonActionId];
            string extractorUpgradeResourceId = descrNode.GetString("extractor_upgrade_resource_id", string.Empty);
            ExtractorUpgradeResource = manager.Player.Resources.Get<IResource>(extractorUpgradeResourceId);
            string startCostAmountId = descrNode.GetString("start_cost_amount_id", "0");
            StartCostAmount = manager.References.Amounts[startCostAmountId].Amount;
            BattlePassPointsRewardIcon = descrNode.GetString("bp_points_icon", string.Empty);
            CurrencyIcon = descrNode.GetString("currency_icon", string.Empty);
            LootResourceIcon = descrNode.GetString("loot_resource_icon", string.Empty);
            ThirdResourceIcon = descrNode.GetString("third_resource_icon", string.Empty);
            LevelTerm = descrNode.GetString("lvl_term", string.Empty);
            ThreatsComplexityTerm = descrNode.GetStringList("threats_complexity_terms");
            StartRitualButtonSound = descrNode.GetString("start_ritual_button_sound", string.Empty);
            CloseDialogButtonSound = descrNode.GetString("close_dialog_button_sound", string.Empty);
            string startButtonRequirementId = descrNode.GetString("start_button_requirement_id", "true_requirement");
            StartButtonRequirement = manager.References.Requirements[startButtonRequirementId].Requirement;
            CurrencyTextTerm = descrNode.GetString("currency_text_term", string.Empty);
            StartButtonTerm = descrNode.GetString("start_button_term", string.Empty);
            HideAnimationTime = descrNode.GetFloat("hide_animation_time", 0.5f);
            _randomId = descrNode.GetString("random_id", string.Empty);

            IDictionary<string, object> threatsDescription = descrNode.GetNode("threats_description");
            foreach (KeyValuePair<string, object> kvp in threatsDescription)
            {
                Threats.Add(kvp.Key, new RitualThreatDescription(manager, kvp.Value as IDictionary<string, object>));
            }

            SiegeDifficultiesRewards = new List<IReward>();
            List<string> siegeRewardsIds = descrNode.GetStringList("siege_difficulties_rewards_ids");
            foreach (string rewardId in siegeRewardsIds)
            {
                SiegeDifficultiesRewards.Add(manager.References.Rewards[rewardId].Reward);
            }

            IDictionary<string, object> threatsCombinations = descrNode.GetNode("threats_combinations");
            foreach (string key in threatsCombinations.Keys)
            {
                _threatsCombination.Add(key, new List<string>(threatsCombinations.GetStringList(key)));
            }

            IList<IDictionary<string, object>> rewardsList = descrNode.GetNodeList("rewards_amount_according_threat");
            RewardsAccodringThreats = new List<ProcessingRewardDescriptionAccordingThreat>(rewardsList.Count);
            foreach (IDictionary<string, object> rewardNode in rewardsList)
            {
                RewardsAccodringThreats.Add(new ProcessingRewardDescriptionAccordingThreat(manager, rewardNode));
            }

            IList<object> extractorsInfo = descrNode.GetObjectList("extractors_info");
            foreach (object item in extractorsInfo)
            {
                IList<object> pair = item as IList<object>;
                int key = pair.GetInt(0);
                string value = pair.GetString(1, string.Empty);
                ExtractorsInfo[key] = value;
            }
        }

        // PORTED_RVA: 0x4f7b830
        public (string, IList<string>) GetRandomThreatCombination(IEntity entity, string prevThreatsId)
        {
            IRandomModel randomModel = entity.Context.Player.Get<RandomModels>("randoms")[_randomId];
            List<string> keys = _threatsCombination.Keys.ToList();
            int index = randomModel.FromRange(0, _threatsCombination.Count);
            while (keys[index] == prevThreatsId)
            {
                index = randomModel.FromRange(0, _threatsCombination.Count);
            }

            return (keys[index], _threatsCombination[keys[index]]);
        }
    }
}
