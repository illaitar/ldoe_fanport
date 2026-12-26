// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BuilderHasUnlockedNeighbourRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class BuilderHasUnlockedNeighbourRequirement : Requirement
    {
        private readonly string _region;
        private readonly bool _hasCell;
        private readonly Vector2 _cell;

        // PORTED_RVA: 0x4752254
        public string LocationId { get; }

        // PORTED_RVA: 0x475225c
        public BuilderHasUnlockedNeighbourRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _region = descrNode.GetString("region", null);
            LocationId = descrNode.GetString("location_id", "home");
            if (descrNode.ContainsKey("cell"))
            {
                List<int> cellList = descrNode.GetIntList("cell");
                if (cellList.Count > 1)
                {
                    _cell = new Vector2(cellList[0], cellList[1]);
                    _hasCell = true;
                }
            }
        }

        // PORTED_RVA: 0x4752460
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.GlobalMap.TryGetLocation(LocationId, out LocationModel location) && location.BuilderModel != null)
            {
                if (!string.IsNullOrEmpty(_region))
                {
                    return location.BuilderModel.HasUnlockedNeighbour(_region);
                }
                if (_hasCell)
                {
                    return location.BuilderModel.HasUnlockedNeighbour(_cell);
                }
            }
            return false;
        }
    }
}
