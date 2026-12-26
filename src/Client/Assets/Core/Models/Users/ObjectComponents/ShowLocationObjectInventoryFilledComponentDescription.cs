// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ShowLocationObjectInventoryFilledComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class ShowLocationObjectInventoryFilledComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fb8044
        public string InventoryKind { get; }

        // PORTED_RVA: 0x5fb804c
        public ShowLocationObjectInventoryFilledComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            InventoryKind = descrNode.GetString("inventory_kind", "default");
        }

        // PORTED_RVA: 0x5fb8104
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb8108
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
