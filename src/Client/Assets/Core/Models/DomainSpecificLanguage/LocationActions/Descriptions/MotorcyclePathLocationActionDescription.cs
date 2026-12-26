// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.MotorcyclePathLocationActionDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class MotorcyclePathLocationActionDescription : SimplePathLocationActionDescription
    {
        public HashSet<Vector3> GetOnBikeDirections = new HashSet<Vector3>
        {
            Vector3.left,
            Vector3.right,
        };

        // PORTED_RVA: 0x45de444
        public MotorcyclePathLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            if (descrNode.ContainsKey("get_on_bike_directions"))
            {
                GetOnBikeDirections.Clear();
                foreach (string direction in descrNode.GetStringList("get_on_bike_directions"))
                {
                    GetOnBikeDirections.Add(GetDirection(direction));
                }
            }
        }

        // PORTED_RVA: 0x45de7d8
        private Vector3 GetDirection(string direction)
        {
            return direction.Equals("right") ? Vector3.right : Vector3.left;
        }
    }
}
