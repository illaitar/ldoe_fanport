// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.ProducerObjectPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using LocalPackages.Producer.Tasks;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class ProducerObjectPointOfInterest : PointOfInterest
    {
        private readonly string _object;

        // PORTED_RVA: 0x46b2bb0
        public ProducerObjectPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _object = descrNode.GetString("object", string.Empty);
        }

        // PORTED_RVA: 0x46b2c60
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            (float sqrDist, Vector3 position) closest = (float.MaxValue, Vector3.one * float.MaxValue);
            foreach (string objectId in ProducerObjectDescriptions.ObjectIdsFor(_object))
            {
                foreach (LocationObjectModel obj in ProducerLocationQueries.ObjectsWithId(location, objectId))
                {
                    float sqrDist = (player.Character.Position - obj.Position).sqrMagnitude;
                    if (sqrDist < closest.sqrDist)
                    {
                        closest = (sqrDist, obj.Position);
                    }
                }
            }
            return closest.position;
        }
    }
}
