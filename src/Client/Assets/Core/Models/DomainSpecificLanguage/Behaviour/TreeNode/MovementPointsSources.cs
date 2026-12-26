// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.MovementPointsSources
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public static class MovementPointsSources
    {
        private const string _pathPointsKey = "path_points";
        private const string _pathPointsBlackboardKey = "path_points_key";

        // PORTED_RVA: 0x4698d0c
        public static IMovementPointsSource Build(IDictionary<string, object> descrNode)
        {
            string blackboardKey = descrNode.GetString(_pathPointsBlackboardKey, string.Empty);
            if (!string.IsNullOrEmpty(blackboardKey))
            {
                return new BlackboardRoutePointsSource(blackboardKey);
            }

            IList<IDictionary<string, object>> rawPoints = descrNode.GetNodeList(_pathPointsKey);
            List<IPointOfInterest> points = new List<IPointOfInterest>(rawPoints.Count);
            for (int i = 0; i < rawPoints.Count; i++)
            {
                points.Add(Description.Description.BuildTypedDescription<IPointOfInterest>(rawPoints[i]));
            }

            return new AuthoredPointsSource(points);
        }
    }
}
