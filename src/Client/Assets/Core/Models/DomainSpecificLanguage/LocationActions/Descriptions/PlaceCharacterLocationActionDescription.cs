// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PlaceCharacterLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class PlaceCharacterLocationActionDescription : SimpleLocationActionDescription
    {
        public string PreviewPrefab
        {
            // PORTED_RVA: 0x45e0810
            get;
        }

        public string Avatar
        {
            // PORTED_RVA: 0x45e0818
            get;
        }

        public string AnalyticsCategory
        {
            // PORTED_RVA: 0x45e0820
            get;
        }

        public string AnalyticsAction
        {
            // PORTED_RVA: 0x45e0828
            get;
        }

        public double Delay
        {
            // PORTED_RVA: 0x45e0830
            get
            {
                return 3.8f;
            }
        }

        public double PlaceDelay
        {
            // PORTED_RVA: 0x45e083c
            get
            {
                return 0.9f;
            }
        }

        // PORTED_RVA: 0x45e0848
        public PlaceCharacterLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PreviewPrefab = descrNode.GetString("preview_prefab", string.Empty);
            Avatar = descrNode.GetString("avatar", string.Empty);
            AnalyticsCategory = descrNode.GetString("analytics_category", string.Empty);
            AnalyticsAction = descrNode.GetString("analytics_action", string.Empty);
        }
    }
}
