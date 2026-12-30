// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackViews
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Client.Models.References;

namespace Assets.Core.Models.InventoryModels.InventoryStack.View
{
    public class InventoryStackViews : DebugDictionary<string, InventoryStackView>
    {
        // PORTED_RVA: 0x5da9470
        public InventoryStackViews(IDictionary<string, object> descrNode)
            : base(
                descrNode is ILazyDiskSection lazySec
                    ? (System.Func<string, (bool, InventoryStackView)>)(key => lazySec.TryMaterializeChild(key, out IDictionary<string, object> raw) ? (true, new InventoryStackView(key, raw)) : (false, null))
                    : null,
                descrNode is ILazyDiskSection lazySec2 ? (System.Func<string, bool>)(key => lazySec2.ContainsChildKey(key)) : null,
                descrNode is ILazyDiskSection lazySec3 ? (System.Func<ICollection<string>>)(() => lazySec3.ChildKeys) : null,
                descrNode is ILazyDiskSection lazySec4 ? (System.Func<int>)(() => lazySec4.ChildCount) : null)
        {
            if (descrNode is ILazyDiskSection)
            {
                return;
            }
            foreach (KeyValuePair<string, object> entry in descrNode)
            {
                Add(entry.Key, new InventoryStackView(entry.Key, (IDictionary<string, object>)entry.Value));
            }
        }
    }
}
