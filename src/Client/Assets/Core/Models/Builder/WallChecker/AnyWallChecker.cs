// PORTED_CLASS: Assets.Core.Models.Builder.WallChecker.AnyWallChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;

namespace Assets.Core.Models.Builder.WallChecker
{
    public class AnyWallChecker : WallChecker
    {
        // PORTED_RVA: 0x5eb084c
        public AnyWallChecker(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5eb0850
        public override bool Check(IGradableBuilding wall) => true;
    }
}
