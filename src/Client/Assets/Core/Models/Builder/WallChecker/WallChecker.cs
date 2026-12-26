// PORTED_CLASS: Assets.Core.Models.Builder.WallChecker.WallChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Builder.WallChecker
{
    public abstract class WallChecker : IWallChecker, ITyped
    {
        // PORTED_RVA: 0x5eb0b88
        public string Type { get; }

        // PORTED_RVA: 0x5eb0628
        protected WallChecker(IDictionary<string, object> descrNode)
        {
            Type = descrNode.GetString("type", string.Empty);
        }

        public abstract bool Check(IGradableBuilding wall);
    }
}
