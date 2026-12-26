// PORTED_CLASS: Assets.Core.Models.Builder.WallChecker.AndWallChecker
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.Building;
using Extensions;

namespace Assets.Core.Models.Builder.WallChecker
{
    public class AndWallChecker : WallChecker
    {
        private readonly List<IWallChecker> _checkers;

        // PORTED_RVA: 0x5eb0158
        public AndWallChecker(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _checkers = new List<IWallChecker>();
            foreach (IDictionary<string, object> checkerNode in descrNode.GetNodeList("checkers"))
            {
                string type = checkerNode.GetString("type", string.Empty);
                _checkers.Add(FactoryManager.Factory.Build<IWallChecker>(type, checkerNode));
            }
        }

        // PORTED_RVA: 0x5eb06b4
        public override bool Check(IGradableBuilding wall)
        {
            return _checkers.All(checker => checker.Check(wall));
        }
    }
}
