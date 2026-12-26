// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CocoonAttackLocationActionDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CocoonAttackLocationActionDescription : LocationActionDescriptionBase
    {
        public float SpawnInterval
        {
            // PORTED_RVA: 0x45d9e74
            get;
        }

        public List<Vector3> PointsFrom
        {
            // PORTED_RVA: 0x45d9e7c
            get;
        }

        public List<Vector3>[] PointsTo
        {
            // PORTED_RVA: 0x45d9e84
            get;
        }

        // PORTED_RVA: 0x45d9e8c
        public CocoonAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SpawnInterval = descrNode.GetFloat("spawn_interval");
            PointsFrom = descrNode.GetVector3List("points_from");
            IList<object> rawPointsTo = descrNode.GetObjectList("points_to");
            PointsTo = new List<Vector3>[rawPointsTo.Count];
            for (int i = 0; i < rawPointsTo.Count; i++)
            {
                PointsTo[i] = ((IList<object>)rawPointsTo[i]).GetVector3List();
            }
        }
    }
}
