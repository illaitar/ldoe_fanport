// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.SoundObjectComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class SoundObjectComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fb810c
        public string Sound { get; }

        // PORTED_RVA: 0x5fb8114
        public SoundObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Sound = descrNode.GetString("sound", string.Empty);
        }

        // PORTED_RVA: 0x5fb81cc
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb81d0
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
