// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.HordeRoot
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public class HordeRoot
    {
        private readonly HordeRootDescription _description;
        private readonly Dictionary<string, RootPointDescription> _pointsDictionary;
        private readonly int _lastPointIndex;
        private Dictionary<RootPointDescription, int> _pointsMap;

        // PORTED_RVA: 0x5d36c20
        public HordeRoot(HordeRootDescription description, Dictionary<string, RootPointDescription> pointsDictionary)
        {
            _description = description;
            _pointsDictionary = pointsDictionary;
            _lastPointIndex = _description.Points.Count - 1;
            _pointsMap = new Dictionary<RootPointDescription, int>();
            for (int i = 0; i < _description.Points.Count; i++)
            {
                _pointsMap[_pointsDictionary[_description.Points[i]]] = i;
            }
        }

        // PORTED_RVA: 0x5d36dc0
        public List<RootPointDescription> GetNextPoints(RootPointDescription current)
        {
            List<RootPointDescription> result = new List<RootPointDescription>();
            result.Add(current);
            if (!IsTheEndOfRoot(current))
            {
                int index = _pointsMap[current];
                for (int i = index + 1; i < _description.Points.Count; i++)
                {
                    result.Add(_pointsDictionary[_description.Points[i]]);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5d370a4
        public bool HasPoint(RootPointDescription point)
        {
            return _pointsMap.ContainsKey(point);
        }

        // PORTED_RVA: 0x5d3703c
        public bool IsTheEndOfRoot(RootPointDescription current)
        {
            return _pointsMap[current] == _lastPointIndex;
        }

        // PORTED_RVA: 0x5d370fc
        public bool Check(Player player, global::Assets.Core.Models.Arguments.Arguments args)
        {
            return _description.Requirement.Check(player, args);
        }
    }
}
