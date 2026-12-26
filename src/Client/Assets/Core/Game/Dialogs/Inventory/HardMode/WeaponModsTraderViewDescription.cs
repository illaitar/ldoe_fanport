// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.WeaponModsTraderViewDescription
namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class WeaponModsTraderViewDescription
    {
        public string InventoryId
        {
            // PORTED_RVA: 0x50c6624
            get;
            // PORTED_RVA: 0x50c662c
            private set;
        }

        public global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Dialogs.Inventory.HardMode.WeaponModsTraderResipe> Recipes
        {
            // PORTED_RVA: 0x50c6634
            get;
            // PORTED_RVA: 0x50c663c
            private set;
        }

        // PORTED_RVA: 0x50c6644
        public WeaponModsTraderViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            InventoryId = global::Extensions.RawNodeExtension.GetString(descrNode, "inventory_id", string.Empty);
            Recipes = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Dialogs.Inventory.HardMode.WeaponModsTraderResipe>();
            global::System.Collections.Generic.IDictionary<string, object> recipesNode = global::Extensions.RawNodeExtension.GetNode(descrNode, "recipes");
            foreach (global::System.Collections.Generic.KeyValuePair<string, object> kvp in recipesNode)
            {
                Recipes[kvp.Key] = new global::Assets.Core.Game.Dialogs.Inventory.HardMode.WeaponModsTraderResipe(global::Extensions.RawNodeExtension.GetNode(recipesNode, kvp.Key));
            }
        }
    }
}
