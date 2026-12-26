// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.WeaponModsTraderResipe
namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class WeaponModsTraderResipe
    {
        public global::System.Collections.Generic.List<global::Assets.Core.Models.Tuple.CustomTuple<string, int>> Items
        {
            // PORTED_RVA: 0x50c61ac
            get;
            // PORTED_RVA: 0x50c61b4
            private set;
        }

        // PORTED_RVA: 0x50c61bc
        public WeaponModsTraderResipe(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Items = new global::System.Collections.Generic.List<global::Assets.Core.Models.Tuple.CustomTuple<string, int>>();
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IDictionary<string, object>> nodeList = global::Extensions.RawNodeExtension.GetNodeList(descrNode, "recipe_stack_ids");
            foreach (global::System.Collections.Generic.IDictionary<string, object> item in nodeList)
            {
                Items.Add(new global::Assets.Core.Models.Tuple.CustomTuple<string, int>(
                    global::Extensions.RawNodeExtension.GetString(item, "stack_id", string.Empty),
                    global::Extensions.RawNodeExtension.GetInt(item, "amount")));
            }
        }
    }
}
