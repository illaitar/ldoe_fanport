// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.Logics.TimerQuestTaskViewLogicDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.QuestsNew.View.Logics
{
    public class TimerQuestTaskViewLogicDescription : IQuestTaskViewLogicDescription, ITyped
    {
        // PORTED_RVA: 0x5c76cc4
        public string Type { get; }

        // PORTED_RVA: 0x5c76ccc
        public string TsAmountId { get; }

        // PORTED_RVA: 0x5c76cd4
        public TimerQuestTaskViewLogicDescription(IDictionary<string, object> initNode)
        {
            Type = initNode.GetString("type", string.Empty);
            TsAmountId = initNode.GetString("ts_amount_id", string.Empty);
        }
    }
}
