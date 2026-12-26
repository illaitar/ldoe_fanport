// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.StackComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class StackComponentDescription : ObjectComponentDescription
    {
        private IInventoryStack _stack;

        // PORTED_RVA: 0x5fb81d4
        public StackComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5fb8240
        public void SetStack(IInventoryStack stack)
        {
            _stack = stack;
        }

        // PORTED_RVA: 0x5fb8248
        public IInventoryStack GetStack()
        {
            return _stack;
        }

        // PORTED_RVA: 0x5fb8250
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb8254
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
