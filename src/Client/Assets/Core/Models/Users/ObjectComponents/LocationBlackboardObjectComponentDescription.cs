// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.LocationBlackboardObjectComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class LocationBlackboardObjectComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fb0d80
        public LocationBlackboardObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5fb0dec
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb0df0
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
