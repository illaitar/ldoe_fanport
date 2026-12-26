// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.PlayerInventoryObjectComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class PlayerInventoryObjectComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fb5c2c
        public string Inventory { get; }

        // PORTED_RVA: 0x5fb5c34
        public PlayerInventoryObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Inventory = descrNode.GetString("inventory", string.Empty);
        }

        // PORTED_RVA: 0x5fb5cec
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb5cf0
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
