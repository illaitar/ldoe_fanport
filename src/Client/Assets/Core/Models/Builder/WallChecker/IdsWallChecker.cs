// PORTED_CLASS: Assets.Core.Models.Builder.WallChecker.IdsWallChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Extensions;

namespace Assets.Core.Models.Builder.WallChecker
{
    public class IdsWallChecker : WallChecker
    {
        private readonly HashSet<string> _ids;
        private readonly bool _isBlackList;

        // PORTED_RVA: 0x5eb0858
        public IdsWallChecker(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _ids = descrNode.GetHashSetString("ids");
            _isBlackList = descrNode.GetBool("is_blacklist", false);
        }

        // PORTED_RVA: 0x5eb0900
        public override bool Check(IGradableBuilding wall)
        {
            if (wall == null)
            {
                return false;
            }
            return _ids.Contains(wall.CurrentGradeDescription.Id) != _isBlackList;
        }
    }
}
