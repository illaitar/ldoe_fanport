// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.LocationActionDescriptionBase
using Assets.Core.Models.Description;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public abstract class LocationActionDescriptionBase : TypedDescription
    {
        public bool CreateView
        {
            // PORTED_RVA: 0x45de2ec
            get;
        }

        public bool Serialize
        {
            // PORTED_RVA: 0x45de2f4
            get;
        }

        // PORTED_RVA: 0x45d5cb8
        protected LocationActionDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CreateView = descrNode.GetBool("create_view", true);
            Serialize = descrNode.GetBool("serialize");
        }
    }
}
