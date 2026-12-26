// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.Vector3ObjectComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class Vector3ObjectComponentDescription : ObjectComponentDescription
    {
        private readonly Vector3 _vector;

        // PORTED_RVA: 0x5fb89c4
        public Vector3ObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _vector = descrNode.GetVector3("vector", default(Vector3));
        }

        // PORTED_RVA: 0x5fb8a6c
        public Vector3 GetVector3()
        {
            return _vector;
        }

        // PORTED_RVA: 0x5fb8a78
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb8a7c
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
