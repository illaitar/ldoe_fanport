// PORTED_CLASS: Assets.Core.Models.DecorObjects.Views.LocationMultiTriggerItemView
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DecorObjects.Views
{
    public sealed class LocationMultiTriggerItemView
    {
        public Vector3 Center { get; private set; }
        public Vector3 Size { get; private set; }

        // PORTED_RVA: 0x5e22a14
        public LocationMultiTriggerItemView(IDictionary<string, object> node)
        {
            Center = node.GetVector3("center", default);
            Size = node.GetVector3("size", default);
        }
    }
}
