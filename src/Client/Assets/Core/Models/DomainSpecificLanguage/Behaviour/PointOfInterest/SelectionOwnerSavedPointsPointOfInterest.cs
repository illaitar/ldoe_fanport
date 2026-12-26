// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.SelectionOwnerSavedPointsPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public abstract class SelectionOwnerSavedPointsPointOfInterest : PointOfInterest
    {
        private readonly List<string> _points;
        private readonly float _pointDistanceThreshold;

        // PORTED_RVA: 0x46a9b40
        protected SelectionOwnerSavedPointsPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _points = descrNode.GetStringList("points");
            _pointDistanceThreshold = descrNode.GetFloat("point_distance_threshold", -1f);
        }

        // PORTED_RVA: 0x46a9f44
        protected IEnumerable<Vector3> GetFilteredPoints(CharacterModel owner)
        {
            float sqrThreshold = _pointDistanceThreshold >= 0f
                ? _pointDistanceThreshold * _pointDistanceThreshold
                : 0f;

            foreach (string key in _points)
            {
                Vector3 point = owner.GetPointOfInterest(key);
                if ((owner.Position - point).sqrMagnitude > sqrThreshold)
                {
                    yield return point;
                }
            }
        }
    }
}
