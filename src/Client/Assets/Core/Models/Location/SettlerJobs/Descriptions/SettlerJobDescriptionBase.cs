// PORTED_CLASS: Assets.Core.Models.Location.SettlerJobs.Descriptions.SettlerJobDescriptionBase
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Location.SettlerJobs.Descriptions
{
    public abstract class SettlerJobDescriptionBase : TypedDescription, ISettlerJobDescription, ITypedDescription, IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        private readonly List<string> _behaviours;

        // PORTED_RVA: 0x5d1cc80
        public IEnumerable<string> Behaviours => _behaviours;

        // PORTED_RVA: 0x5d1cc88
        protected SettlerJobDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _behaviours = descrNode.GetStringList("behaviours");
        }
    }
}
