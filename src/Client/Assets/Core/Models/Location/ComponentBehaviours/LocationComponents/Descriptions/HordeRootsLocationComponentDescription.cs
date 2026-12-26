// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions.HordeRootsLocationComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions
{
    public class HordeRootsLocationComponentDescription : LocationComponentDescriptionBase
    {
        private Dictionary<string, RootPointDescription> _points;
        private List<HordeRootDescription> _roots;

        // PORTED_RVA: 0x5d3da50
        public Dictionary<string, RootPointDescription> Points => _points;

        // PORTED_RVA: 0x5d3da58
        public List<HordeRootDescription> Roots => _roots;

        // PORTED_RVA: 0x5d3da60
        public HordeRootsLocationComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> pointsNode = descrNode.GetNode("points");
            _points = new Dictionary<string, RootPointDescription>();
            foreach (string key in pointsNode.Keys)
            {
                _points[key] = new RootPointDescription(key, pointsNode.GetNode(key));
            }

            IList<object> rootsList = descrNode.GetObjectList("roots");
            _roots = new List<HordeRootDescription>();
            for (int i = 0; i < rootsList.Count; i++)
            {
                _roots.Add(new HordeRootDescription(rootsList.GetNode(i)));
            }
        }
    }
}
