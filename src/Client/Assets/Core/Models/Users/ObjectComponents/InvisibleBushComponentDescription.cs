// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.InvisibleBushComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class InvisibleBushComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fb0c30
        public InvisibleBushComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5fb0c9c
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb0ca0
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
