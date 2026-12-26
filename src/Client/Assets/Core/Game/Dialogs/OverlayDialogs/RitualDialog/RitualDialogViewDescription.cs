// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.RitualDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    public sealed class RitualDialogViewDescription : Description
    {
        // PORTED_RVA: 0x4f3e2e0
        public string NameTerm { get; }

        // PORTED_RVA: 0x4f3e2e8
        public string DescriptionTerm { get; }

        // PORTED_RVA: 0x4f3e2f0
        public string CurrencyResourceId { get; }

        // PORTED_RVA: 0x4f3e2f8
        public string CurrencyIcon { get; }

        // PORTED_RVA: 0x4f3e300
        public string CurrencyTextTerm { get; }

        // PORTED_RVA: 0x4f3e308
        public string RitualIcon { get; }

        // PORTED_RVA: 0x4f3e310
        public string BattlePassPointsRewardIcon { get; }

        // PORTED_RVA: 0x4f3e318
        public string ExperiencePointsRewardIcon { get; }

        // PORTED_RVA: 0x4f3e320
        public IAmount DefaultCostAmount { get; }

        // PORTED_RVA: 0x4f3e328
        public IAmount ResetTSAmount { get; }

        // PORTED_RVA: 0x4f3e330
        public IReward ResetTimerReward { get; }

        // PORTED_RVA: 0x4f3e338
        public IAmount CostModifierPerCompleteAmount { get; }

        // PORTED_RVA: 0x4f3e340
        public IRequirement ResetToDefaultRequirement { get; }

        // PORTED_RVA: 0x4f3e348
        public string StartRitualButtonSound { get; }

        // PORTED_RVA: 0x4f3e350
        public string GetRewardButtonSound { get; }

        // PORTED_RVA: 0x4f3e358
        public string CloseDialogButtonSound { get; }

        // PORTED_RVA: 0x4f3e360
        public IDictionary<string, RitualThreatDescription> Threats { get; } = new Dictionary<string, RitualThreatDescription>();

        // PORTED_RVA: 0x4f3e368
        public IList<RitualStageDescription> RitualStages { get; } = new List<RitualStageDescription>();

        // PORTED_RVA: 0x4f3e370
        public string ClaimRewardsLogicType { get; }

        // PORTED_RVA: 0x4f3e378
        public string GradeRewardDialogContentId { get; }

        // PORTED_RVA: 0x4f3ae00
        public RitualDialogViewDescription(GameManager manager, string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ResetTSAmount = manager.References.Amounts[descrNode.GetString("reset_ts_amount_id", "")].Amount;
            DefaultCostAmount = manager.References.Amounts[descrNode.GetString("default_cost_amount_id", "")].Amount;
            CostModifierPerCompleteAmount = manager.References.Amounts[descrNode.GetString("cost_modifiers_per_complete_amount_id", "")].Amount;
            ResetToDefaultRequirement = manager.References.Requirements[descrNode.GetString("reset_to_default_requirement_id", "")].Requirement;
            ResetTimerReward = manager.References.Rewards[descrNode.GetString("reset_timer_reward_id", "")].Reward;
            NameTerm = descrNode.GetString("name_term", "");
            DescriptionTerm = descrNode.GetString("description_term", "");
            CurrencyResourceId = descrNode.GetString("currency_resource", "");
            CurrencyTextTerm = descrNode.GetString("currency_text_term", "");
            CurrencyIcon = descrNode.GetString("currency_icon", "");
            RitualIcon = descrNode.GetString("ritual_icon", "");
            StartRitualButtonSound = descrNode.GetString("start_ritual_button_sound", "");
            GetRewardButtonSound = descrNode.GetString("get_reward_button_sound", "");
            CloseDialogButtonSound = descrNode.GetString("close_dialog_button_sound", "");
            ClaimRewardsLogicType = descrNode.GetString("claim_reward_logic_type", "");
            GradeRewardDialogContentId = descrNode.GetString("grade_reward_dialog_content_id", "grade_reward_ritual_window");
            BattlePassPointsRewardIcon = descrNode.GetString("battle_pass_points_reward_icon", "");
            ExperiencePointsRewardIcon = descrNode.GetString("experience_points_reward_icon", "");
            string randomId = descrNode.GetString("random_id", "");

            foreach (IDictionary<string, object> stageNode in descrNode.GetNodeList("ritual_stages"))
            {
                RitualStages.Add(new RitualStageDescription(randomId, manager, stageNode));
            }

            foreach (KeyValuePair<string, object> pair in descrNode.GetNode("threats"))
            {
                Threats.Add(pair.Key, new RitualThreatDescription(manager, (IDictionary<string, object>)pair.Value));
            }
        }
    }
}
