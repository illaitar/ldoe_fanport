// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.PetInventoryStack
using System.Collections.Generic;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class PetInventoryStack : PetInventoryStackBase<PetInventoryStackDescription>
    {
        // PORTED_RVA: 0x5d809a8
        public PetInventoryStack(string id, PetInventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
        }

        // PORTED_RVA: 0x5d80a18
        protected override IDictionary<string, object> GetCloneRawNode()
        {
            return new Dictionary<string, object>
            {
                ["gender"] = _gender,
                ["name"] = _name,
                ["color"] = _color,
                ["rank"] = _rank,
                ["perks"] = new List<object>(_perks),
                ["uid"] = _uid.Value
            };
        }
    }
}
