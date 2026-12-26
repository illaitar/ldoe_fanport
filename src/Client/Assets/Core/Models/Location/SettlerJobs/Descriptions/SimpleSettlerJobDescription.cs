// PORTED_CLASS: Assets.Core.Models.Location.SettlerJobs.Descriptions.SimpleSettlerJobDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Location.SettlerJobs.Descriptions
{
    public class SimpleSettlerJobDescription : SettlerJobDescriptionBase
    {
        // PORTED_RVA: 0x5d1cd08
        public SimpleSettlerJobDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
