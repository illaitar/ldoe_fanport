// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CustomPlaySoundLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CustomPlaySoundLocationActionDescription : DelayLocationActionDescription
    {
        // PORTED_RVA: 0x45dac88
        public CustomPlaySoundLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IsSimple = true;
        }
    }
}
