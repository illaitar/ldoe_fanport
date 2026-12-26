// PORTED_CLASS: Assets.Core.Models.DailyLogin.DailyLoginDialogItemDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.DailyLogin
{
    public class DailyLoginDialogItemDescription : Description.Description
    {
        public int DayAmount { get; }
        public IReward Reward { get; }
        public int CellTypeState { get; }

        // PORTED_RVA: 0x5e2b784
        public DailyLoginDialogItemDescription(IDictionary<string, object> descrNode, int dayAmount)
            : base(string.Empty, descrNode)
        {
            DayAmount = dayAmount;
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            CellTypeState = descrNode.GetInt("cell_type_state", 0);
        }

        // PORTED_RVA: 0x5e2b878
        public bool IsActive(int checkedDaysCount)
        {
            return DayAmount <= checkedDaysCount;
        }

        // PORTED_RVA: 0x5e2b888
        public bool IsClaimed(int claimedRewardsCount)
        {
            return DayAmount <= claimedRewardsCount;
        }
    }
}
