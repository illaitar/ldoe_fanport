// PORTED_CLASS: Assets.Core.Models.Builder.WallChecker.MinWallChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Extensions;

namespace Assets.Core.Models.Builder.WallChecker
{
    public class MinWallChecker : WallChecker
    {
        private readonly int _minimumLevelRequirement;

        // PORTED_RVA: 0x5eb0a5c
        public MinWallChecker(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _minimumLevelRequirement = descrNode.GetInt("minimum_level_requirement", 0);
        }

        // PORTED_RVA: 0x5eb0acc
        public override bool Check(IGradableBuilding wall)
        {
            if (wall == null)
            {
                return false;
            }
            return wall.GradeIndex + 1 >= _minimumLevelRequirement;
        }
    }
}
