// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.ClosestBuildingPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class ClosestBuildingPointOfInterest : WrappedPointOfInterest
    {
        private readonly List<string> _buildings;

        // PORTED_RVA: 0x46a7eb8
        public ClosestBuildingPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _buildings = descrNode.GetStringList("buildings");
        }

        // PORTED_RVA: 0x46a7f2c
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 origin = _point.Generate(player, location, owner, arguments);
            Vector3 result = Vector3.positiveInfinity;
            float minSqrDist = float.MaxValue;
            foreach (IBuilding building in location.BuilderModel.IterateBuildings())
            {
                if (_buildings.Contains(building.Description.Id))
                {
                    Vector3 pos = location.GetWorldPosition(building);
                    float sqrDist = (origin - pos).sqrMagnitude;
                    if (sqrDist < minSqrDist)
                    {
                        result = pos;
                        minSqrDist = sqrDist;
                    }
                }
            }
            return result;
        }
    }
}
