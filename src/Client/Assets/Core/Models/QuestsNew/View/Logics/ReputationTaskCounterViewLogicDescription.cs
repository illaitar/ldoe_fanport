// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.Logics.ReputationTaskCounterViewLogicDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.QuestsNew.View.Logics
{
    public class ReputationTaskCounterViewLogicDescription : IQuestTaskViewLogicDescription, ITyped
    {
        // PORTED_RVA: 0x5c765fc
        public string Type { get; }

        // PORTED_RVA: 0x5c76604
        public string ReputationResourceId { get; }

        // PORTED_RVA: 0x5c7660c
        public ReputationTaskCounterViewLogicDescription(IDictionary<string, object> initNode)
        {
            Type = initNode.GetString("type", string.Empty);
            ReputationResourceId = initNode.GetString("reputation_resource_id", string.Empty);
        }
    }
}
