// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.CatchPlayerCharacterComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class CatchPlayerCharacterComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fae7a4
        public Vector3 LocalPosition { get; }

        // PORTED_RVA: 0x5fae7b0
        public CatchPlayerCharacterComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LocalPosition = descrNode.GetVector3("local_position", default(Vector3));
        }

        // PORTED_RVA: 0x5fae8d8
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fae8dc
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
