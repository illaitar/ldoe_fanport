// PORTED_CLASS: Assets.Core.Models.DailyLogin.DailyLoginRewardsSetList
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.DailyLogin
{
    public class DailyLoginRewardsSetList : Description.Description, IDailyLoginRewardsSetList, IIdentified
    {
        public bool SkipOnlyForAds { get; }
        public IRequirement ActiveRequirement { get; }
        public IAmount StartTs { get; }
        public IAmount EndTs { get; }
        public IList<DailyLoginDialogWeekDescription> Weeks { get; }
        public PaymentDescription SkipDayPayment { get; }
        public int AllRewardsCount { get; }
        public string HeaderTerm { get; }

        // PORTED_RVA: 0x5e2bd6c
        public DailyLoginRewardsSetList(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            HeaderTerm = descrNode.GetString("header_term", "calendar_daily_bonus_season_main_name");
            SkipOnlyForAds = descrNode.GetBool("skip_only_for_ads", false);
            ActiveRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("active_requirement"));
            StartTs = BuildTypedDescription<IAmount>(descrNode.GetValue("start_ts", (object)0));
            EndTs = BuildTypedDescription<IAmount>(descrNode.GetValue("end_ts", (object)0));

            IList<IDictionary<string, object>> weeksNodes = descrNode.GetNodeList("weeks");
            Weeks = new List<DailyLoginDialogWeekDescription>(weeksNodes.Count);
            for (int i = 0; i < weeksNodes.Count; i++)
            {
                Weeks.Add(new DailyLoginDialogWeekDescription(weeksNodes[i], i));
            }

            if (descrNode.ContainsKey("skip_day_payment"))
            {
                IDictionary<string, object> skipDayPaymentNode = descrNode.GetNode("skip_day_payment");
                SkipDayPayment = FactoryManager.Factory.Build<PaymentDescription>(skipDayPaymentNode.GetString("type", ""), skipDayPaymentNode);
            }

            AllRewardsCount = Weeks.Sum(week => week.Items.Count);
        }
    }
}
