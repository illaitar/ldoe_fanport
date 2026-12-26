// PORTED_CLASS: Client.Models.Bestiary.BestiaryDescription
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Client.Models.Users.EventModel;
using Extensions;

namespace Client.Models.Bestiary
{
    public sealed class BestiaryDescription : EventModelDescription
    {
        // PORTED_RVA: 0x4d85824
        public string LevelResourceExperienceId { get; }

        // PORTED_RVA: 0x4d8582c
        public string CurrencyResourceId { get; }

        // PORTED_RVA: 0x4d85834
        public IAmount EndTsAmount { get; }

        // PORTED_RVA: 0x4d8583c
        public string TimerTerm { get; }

        // PORTED_RVA: 0x4d85844
        public string TimerEndedTerm { get; }

        // PORTED_RVA: 0x4d8584c
        public string ResourceTerm { get; }

        // PORTED_RVA: 0x4d85854
        public string MainQuestCompleteTasksTerm { get; }

        // PORTED_RVA: 0x4d8585c
        public string MainQuestCompletePreviousTasksTerm { get; }

        // PORTED_RVA: 0x4d85864
        public IList<BestiaryPageDescription> BestiaryPages { get; }

        // PORTED_RVA: 0x4d8586c
        public string AnalyticsCategory { get; }

        // PORTED_RVA: 0x4d85874
        public string AnalyticsAction { get; }

        // PORTED_RVA: 0x4d8587c
        public string ClaimRewardTerm { get; }

        // PORTED_RVA: 0x4d85884
        public string AwardedQuestTerm { get; }

        // PORTED_RVA: 0x4d8588c
        public string DialogOpenSound { get; }

        // PORTED_RVA: 0x4d85894
        public string TabOpenSound { get; }

        // PORTED_RVA: 0x4d8589c
        public string TakeRewardSound { get; }

        // PORTED_RVA: 0x4d858a4
        public string TutorialContentView { get; }

        // PORTED_RVA: 0x4d858ac
        public BestiaryDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LevelResourceExperienceId = descrNode.GetString("level_experience_resource_id", string.Empty);
            CurrencyResourceId = descrNode.GetString("currency_resource_id", string.Empty);
            EndTsAmount = BuildTypedDescription<IAmount>(descrNode.GetValue("end_ts", (object)0));
            TimerTerm = descrNode.GetString("timer_term", "event_calendar_event_ongoing_caption");
            TimerEndedTerm = descrNode.GetString("timer_ended_term", "contract_event_ended");
            ResourceTerm = descrNode.GetString("resource_term", "ui_reputation_item_window_level");
            MainQuestCompleteTasksTerm = descrNode.GetString("main_quest_all_quests_term", "birthday_2024_bestiary_complete_tasks");
            MainQuestCompletePreviousTasksTerm = descrNode.GetString("main_quest_previous_page_term", "birthday_2024_bestiary_complete_previous_tasks");
            AnalyticsCategory = descrNode.GetString("analytics_category", "hunting_24");
            AnalyticsAction = descrNode.GetString("analytics_action", "bestiary");
            ClaimRewardTerm = descrNode.GetString("claim_reward_term", "ui_inventory_reputation_label_reward");
            AwardedQuestTerm = descrNode.GetString("awarded_quest_term", "sync_tasks_notification_bp_task_complete_text");
            DialogOpenSound = descrNode.GetString("dialog_open_sound", "sounds_bestiary_open");
            TabOpenSound = descrNode.GetString("tab_open_sound", "sounds_bestiary_tab");
            TakeRewardSound = descrNode.GetString("take_reward_sound", "sounds_bestiary_award");
            TutorialContentView = descrNode.GetString("tutorial_content_view", string.Empty);
            BestiaryPages = descrNode.TryGetNode("pages").Select(page => new BestiaryPageDescription(page.Key, page.Value as IDictionary<string, object>)).ToList();
        }

        // PORTED_RVA: 0x4d85f74
        public override IEventModel CreateModel(EventModelContext context, IDictionary<string, object> initNode)
        {
            return new BestiaryModel(context, initNode, this);
        }
    }
}
