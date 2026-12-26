// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.RandomPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class RandomPointOfInterest : PointOfInterest
    {
        private List<IPointOfInterest> _points;

        // PORTED_RVA: 0x46b5860
        public RandomPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _points = new List<IPointOfInterest>();
            foreach (object item in descrNode.GetArray("points"))
            {
                _points.Add(BuildTypedDescription<IPointOfInterest>((IDictionary<string, object>)item));
            }
        }

        // PORTED_RVA: 0x46b5c8c
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            return _points[Random.Range(0, _points.Count)].Generate(player, location, owner, arguments);
        }
    }
}
