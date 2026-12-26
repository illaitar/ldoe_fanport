// PORTED_CLASS: Assets.Core.Models.RaidLocations.RequiredWallGrades
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.RaidGraph;
using Extensions;

namespace Assets.Core.Models.RaidLocations
{
    public class RequiredWallGrades
    {
        private readonly int _gradeIndex;
        private readonly int _minCount;
        private readonly int _maxCount;

        // PORTED_RVA: 0x5c4ca34
        public RequiredWallGrades(IDictionary<string, object> descNode)
        {
            _gradeIndex = descNode.GetInt("grade_index", 0);
            _minCount = descNode.GetInt("min_count", 0);
            _maxCount = descNode.GetInt("max_count", 0);
        }

        // PORTED_RVA: 0x5c4cfd4
        public bool Check(RaidStat stat)
        {
            if (!stat.OverallWalls.TryGetValue(_gradeIndex, out List<IGradableBuilding> walls))
            {
                walls = new List<IGradableBuilding>();
            }
            return walls.Count >= _minCount && walls.Count <= _maxCount;
        }
    }
}
