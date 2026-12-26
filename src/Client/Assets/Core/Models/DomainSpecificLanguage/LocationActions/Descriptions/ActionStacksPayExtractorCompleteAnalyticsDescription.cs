// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ActionStacksPayExtractorCompleteAnalyticsDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ActionStacksPayExtractorCompleteAnalyticsDescription : global::Assets.Core.Models.Description.Description
    {
        public string Label
        {
            // PORTED_RVA: 0x45d5d70
            get;
        }

        public Dictionary<string, string> ExtractorLevelResources
        {
            // PORTED_RVA: 0x45d5d78
            get;
        }

        public int DefaultExtractorLevel
        {
            // PORTED_RVA: 0x45d5d80
            get;
        }

        // PORTED_RVA: 0x45d5d88
        public ActionStacksPayExtractorCompleteAnalyticsDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Label = descrNode.GetString("label", "complete");
            ExtractorLevelResources = descrNode.GetDictionaryStringString("extractor_level_resources");
            DefaultExtractorLevel = descrNode.GetInt("default_extractor_level", 1);
        }
    }
}
