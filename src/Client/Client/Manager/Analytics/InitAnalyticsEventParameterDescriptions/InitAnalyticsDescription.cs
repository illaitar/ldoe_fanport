// PORTED_CLASS: Client.Manager.Analytics.InitAnalyticsEventParameterDescriptions.InitAnalyticsDescription
using System.Collections.Generic;
using Assets.Core.Manager.InitAnalyticsEventParameterDescriptions;
using Assets.Core.Models.Description;
using Extensions;

namespace Client.Manager.Analytics.InitAnalyticsEventParameterDescriptions
{
    public class InitAnalyticsDescription : Description
    {
        public string Category { get; }
        public bool SendToDevToDev { get; }
        public bool SendToFluent { get; }
        public bool SendManual { get; }
        public Descriptions<IInitAnalyticsEventParameterDescription> EventParameters { get; }
        public IList<IInitAnalyticsMultipleParametersDescription> MultipleParameters { get; }

        // PORTED_RVA: 0x4eaa2ec
        public InitAnalyticsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Category = descrNode.GetString("category", "");
            SendToDevToDev = descrNode.GetBool("send_to_dev_to_dev", true);
            SendToFluent = descrNode.GetBool("send_to_fluent", true);
            EventParameters = CreateTypedDescriptions<IInitAnalyticsEventParameterDescription>(descrNode.GetNode("event_parameters"));
            MultipleParameters = CreateTypedDescriptionList<IInitAnalyticsMultipleParametersDescription>(descrNode.GetNodeList("multiple_parameters"));
            SendManual = descrNode.GetBool("send_manual", false);
        }
    }
}
