// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.ClampedToCirclePointOfInterest
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class ClampedToCirclePointOfInterest : WrappedPointOfInterest
    {
        private readonly IPointOfInterest _circleCenter;
        private readonly IAmount _radius;

        // PORTED_RVA: 0x46a7948
        public ClampedToCirclePointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> centerNode = descrNode.GetNode("circle_center");
            _circleCenter = FactoryManager.Factory.Build<IPointOfInterest>(centerNode.GetString("type", string.Empty), centerNode);
            _radius = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("radius", 1));
        }

        // PORTED_RVA: 0x46a7bd8
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            Vector3 point = _point.Generate(player, location, owner, arguments);
            Vector3 center = _circleCenter.Generate(player, location, owner, arguments);
            double radius = _radius.Generate(player, arguments);
            Vector2 delta = new Vector2(point.x - center.x, point.z - center.z);
            if (delta.sqrMagnitude > radius * radius)
            {
                Vector3 dir = new Vector3(delta.x, 0f, delta.y).normalized;
                float r = (float)radius;
                return new Vector3(center.x + dir.x * r, point.y, center.z + dir.z * r);
            }
            return point;
        }
    }
}
