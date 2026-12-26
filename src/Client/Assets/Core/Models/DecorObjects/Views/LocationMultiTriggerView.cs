// PORTED_CLASS: Assets.Core.Models.DecorObjects.Views.LocationMultiTriggerView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DecorObjects.Views
{
    public sealed class LocationMultiTriggerView : LocationDecorObjectView
    {
        public List<LocationMultiTriggerItemView> Colliders { get; private set; }

        // PORTED_RVA: 0x5e22ad8
        public LocationMultiTriggerView(string id, IDictionary<string, object> node) : base(id, node)
        {
            Colliders = new List<LocationMultiTriggerItemView>();
            foreach (IDictionary<string, object> item in node.GetNodeList("colliders"))
            {
                Colliders.Add(new LocationMultiTriggerItemView(item));
            }
        }
    }
}
