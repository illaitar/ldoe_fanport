// PORTED_CLASS: Assets.Core.Models.DailyLogin.DailyLoginDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.DailyLogin
{
    public class DailyLoginDescription : Description.Description
    {
        public string ExpiredNotifyContentId { get; }
        public string AdsActionId { get; }
        public IReward OpenDialogReward { get; }
        public Descriptions<DailyLoginRewardsSetList> RewardsSetList { get; }
        public string GlobalTimerId { get; }
        public string ConfirmSkipDayContentViewId { get; }
        public IRequirement AdditionalGlobalMapAutoShowDialogRequirement { get; }

        // PORTED_RVA: 0x5e2b51c
        public DailyLoginDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            GlobalTimerId = descrNode.GetString("global_timer_id", "");
            ExpiredNotifyContentId = descrNode.GetString("expired_notify_content_id", "");
            AdsActionId = descrNode.GetString("ads_action_id", "");
            OpenDialogReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("open_dialog_reward"));
            RewardsSetList = CreateDescriptions<DailyLoginRewardsSetList>(descrNode.GetNode("rewards_set_list"));
            ConfirmSkipDayContentViewId = descrNode.GetString("confirm_skip_day_content_view_id", "");
            AdditionalGlobalMapAutoShowDialogRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("additional_global_map_auto_show_dialog_requirement"));
        }
    }
}
