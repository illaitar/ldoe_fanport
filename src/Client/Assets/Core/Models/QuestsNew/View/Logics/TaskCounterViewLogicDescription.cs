// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.Logics.TaskCounterViewLogicDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.QuestsNew.View.Logics
{
    public class TaskCounterViewLogicDescription : IQuestTaskViewLogicDescription, ITyped
    {
        // PORTED_RVA: 0x5c73788
        public string Type { get; }

        // PORTED_RVA: 0x5c73790
        public int MaxCounterValue { get; }

        // PORTED_RVA: 0x5c73798
        public TaskCounterViewLogicDescription(IDictionary<string, object> initNode)
        {
            Type = initNode.GetString("type", string.Empty);
            MaxCounterValue = initNode.GetInt("max_counter_value", 0);
        }
    }
}
