// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BuilderHasUnlockedNeighbourChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BuilderHasUnlockedNeighbourChecker : LocationObjectCheckerBase
    {
        private readonly string _region;
        private readonly bool _hasCell;
        private readonly Vector2 _cell;

        // PORTED_RVA: 0x6051a84
        public BuilderHasUnlockedNeighbourChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _region = descrNode.GetString("region", null);
            if (descrNode.ContainsKey("cell"))
            {
                List<int> cell = descrNode.GetIntList("cell");
                if (cell.Count > 1)
                {
                    _hasCell = true;
                    _cell = new Vector2(cell[0], cell[1]);
                }
            }
        }

        // PORTED_RVA: 0x6051c1c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            IBuilderModel builderModel = context.LocationModel?.BuilderModel;
            if (builderModel != null)
            {
                if (!string.IsNullOrEmpty(_region))
                {
                    return builderModel.HasUnlockedNeighbour(_region);
                }
                if (_hasCell)
                {
                    return builderModel.HasUnlockedNeighbour(_cell);
                }
            }
            return false;
        }
    }
}
