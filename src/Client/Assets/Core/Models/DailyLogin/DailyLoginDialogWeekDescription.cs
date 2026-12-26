// PORTED_CLASS: Assets.Core.Models.DailyLogin.DailyLoginDialogWeekDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.DailyLogin
{
    public class DailyLoginDialogWeekDescription : Description.Description
    {
        private const int DaysInWeek = 7;

        public IList<DailyLoginDialogItemDescription> Items { get; }

        // PORTED_RVA: 0x5e2b8a0
        public DailyLoginDialogWeekDescription(IDictionary<string, object> descrNode, int weekNumber)
            : base(string.Empty, descrNode)
        {
            IList<IDictionary<string, object>> itemsNodes = descrNode.GetNodeList("items");
            Items = new List<DailyLoginDialogItemDescription>(itemsNodes.Count);
            int dayAmount = weekNumber * DaysInWeek;
            foreach (IDictionary<string, object> itemNode in itemsNodes)
            {
                dayAmount++;
                Items.Add(new DailyLoginDialogItemDescription(itemNode, dayAmount));
            }
        }
    }
}
