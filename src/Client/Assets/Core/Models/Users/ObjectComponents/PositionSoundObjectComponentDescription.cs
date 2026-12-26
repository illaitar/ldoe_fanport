// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.PositionSoundObjectComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class PositionSoundObjectComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fb5f8c
        public string Sound { get; }

        // PORTED_RVA: 0x5fb5f94
        public Vector3 Position { get; }

        // PORTED_RVA: 0x5fb5fa0
        public PositionSoundObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Sound = descrNode.GetString("sound", string.Empty);
            Position = descrNode.GetVector3("position", default(Vector3));
        }

        // PORTED_RVA: 0x5fb609c
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb60a0
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
