// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.LoadLevelLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class LoadLevelLocationActionDescription : LocationActionDescriptionBase
    {
        public string Level
        {
            // PORTED_RVA: 0x45de208
            get;
        }

        public string GlobalLocation
        {
            // PORTED_RVA: 0x45de210
            get;
        }

        // PORTED_RVA: 0x45de218
        public LoadLevelLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Level = descrNode.GetString("level", string.Empty);
            GlobalLocation = descrNode.GetString("global_location", string.Empty);
        }
    }
}
