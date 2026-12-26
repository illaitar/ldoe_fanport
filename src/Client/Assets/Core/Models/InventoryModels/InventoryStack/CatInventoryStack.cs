// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.CatInventoryStack
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class CatInventoryStack : CatInventoryStackBase
    {
        // PORTED_RVA: 0x5d787bc, 0x5d787c4
        public bool InHouse { get; private set; }

        // PORTED_RVA: 0x5d787cc, 0x5d787d4
        public bool Busy { get; private set; }

        // PORTED_RVA: 0x5d787dc
        public CatInventoryStack(string id, InventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
            InHouse = initNode.GetBool("in_house", false);
            Busy = initNode.GetBool("busy", false);
        }

        // PORTED_RVA: 0x5d78aa4
        public void SetInHouse(bool inHouse)
        {
            InHouse = inHouse;
            CallChanged();
        }

        // PORTED_RVA: 0x5d78b00
        public void SetBusy(bool busy)
        {
            Busy = busy;
            CallChanged();
        }

        // PORTED_RVA: 0x5d78b5c
        protected override void OnSerialize(ISerializeWriter writer, bool nextValue)
        {
            SerializeCatData(writer, nextValue);
            writer.NextValue();
            writer.WriteKeyValue("in_house", InHouse);
            writer.NextValue();
            writer.WriteKeyValue("busy", Busy);
        }

        // PORTED_RVA: 0x5d795c0
        protected override IDictionary<string, object> GetCloneRawNode()
        {
            Dictionary<string, object> node = CloneCatDataToRawNode();
            node["in_house"] = InHouse;
            node["busy"] = Busy;
            return node;
        }
    }
}
