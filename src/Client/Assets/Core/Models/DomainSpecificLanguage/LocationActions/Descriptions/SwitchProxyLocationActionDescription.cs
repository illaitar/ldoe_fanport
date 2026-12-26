// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SwitchProxyLocationActionDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SwitchProxyLocationActionDescription : ProxyLocationActionDescription
    {
        public List<ValueTuple<string, IRequirement>> Cases
        {
            // PORTED_RVA: 0x45e5660
            get;
        }

        // PORTED_RVA: 0x45e5668
        public SwitchProxyLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("cases");
            Cases = new List<ValueTuple<string, IRequirement>>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                Cases.Add(new ValueTuple<string, IRequirement>(
                    node.GetString("action"),
                    BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"))));
            }
        }
    }
}
