// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.LocationObjectPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class LocationObjectPointOfInterest : PointOfInterest
    {
        // PORTED_RVA: 0x46aeddc
        public ILabel LocationObject { get; }

        // PORTED_RVA: 0x46aede4
        public LocationObjectPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            LocationObject = BuildTypedDescription<ILabel>(new object[] { descrNode.GetValue<object>("location_object") });
        }

        // PORTED_RVA: 0x46aef20
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            string label = LocationObject.GetLabel(owner, arguments);
            (float sqrDist, Vector3 position) closest = (float.MaxValue, Vector3.one * float.MaxValue);
            foreach (LocationObjectModel obj in location.LocationObjects.ForEach(label))
            {
                float sqrDist = (player.Character.Position - obj.Position).sqrMagnitude;
                if (sqrDist < closest.sqrDist)
                {
                    closest = (sqrDist, obj.Position);
                }
            }
            return closest.position;
        }
    }
}
