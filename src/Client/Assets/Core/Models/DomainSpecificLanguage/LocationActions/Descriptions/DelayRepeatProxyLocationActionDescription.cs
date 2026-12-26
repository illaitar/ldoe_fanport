// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.DelayRepeatProxyLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class DelayRepeatProxyLocationActionDescription : ProxyLocationActionDescription
    {
        public readonly List<float> DelayRange;
        public readonly double FinishDelay;
        public readonly IAmount RepeatAmount;
        // PORTED_RVA: 0x45db9e8
        public DelayRepeatProxyLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RepeatAmount = BuildTypedDescription<IAmount>(descrNode.GetValue<object>("repeat_amount"));
            DelayRange = descrNode.GetFloatList("delay_range");
            FinishDelay = descrNode.GetDouble("finish_delay");
        }
    }
}
