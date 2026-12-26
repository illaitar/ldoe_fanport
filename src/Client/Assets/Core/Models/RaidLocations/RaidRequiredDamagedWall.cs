// PORTED_CLASS: Assets.Core.Models.RaidLocations.RaidRequiredDamagedWall
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.RaidGraph;

namespace Assets.Core.Models.RaidLocations
{
    public class RaidRequiredDamagedWall
    {
        private readonly int _wallGradeIndex;
        private readonly int _wallsAmount;

        // PORTED_RVA: 0x5c4ca08
        public RaidRequiredDamagedWall(int wallGradeIndex, int wallsAmount)
        {
            _wallGradeIndex = wallGradeIndex;
            _wallsAmount = wallsAmount;
        }

        // PORTED_RVA: 0x5c4cea0
        public bool Check(RaidStat stat)
        {
            if (!stat.WallsDamaged.TryGetValue(_wallGradeIndex, out HashSet<IBuilding> walls))
            {
                walls = new HashSet<IBuilding>();
            }
            return walls.Count >= _wallsAmount;
        }
    }
}
