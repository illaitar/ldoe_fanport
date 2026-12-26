// PORTED_CLASS: Assets.Core.Models.DecorObjects.Views.RandomDecorView
using System.Collections.Generic;
using Assets.Core.Models.Randoms;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DecorObjects.Views
{
    public sealed class RandomDecorView : global::Assets.Core.Models.Description.Description
    {
        private readonly List<string> _decorObjects;

        // PORTED_RVA: 0x5e22eb4
        public RandomDecorView(string id, IDictionary<string, object> node) : base(id, node)
        {
            _decorObjects = node.GetStringList("decor_objects");
        }

        // PORTED_RVA: 0x5e22f3c
        public LocationDecorObjectView GetView(References references, IRandomModel random)
        {
            int index = random.FromRange(0, _decorObjects.Count, true);
            return references.LocationDecorObjectViews[_decorObjects[index]];
        }
    }
}
