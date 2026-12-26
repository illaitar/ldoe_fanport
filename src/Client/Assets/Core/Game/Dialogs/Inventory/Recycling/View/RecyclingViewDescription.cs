// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Recycling.View.RecyclingViewDescription
namespace Assets.Core.Game.Dialogs.Inventory.Recycling.View
{
    public class RecyclingViewDescription
    {
        public global::System.Collections.Generic.Dictionary<string, string> RecyclingTypes = new global::System.Collections.Generic.Dictionary<string, string>();
        public global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Dialogs.Inventory.Recycling.View.RecyclingItemViewDescription> RecyclingItems = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Dialogs.Inventory.Recycling.View.RecyclingItemViewDescription>();

        public bool CanAttemptsCountBeLessThenOne
        {
            // PORTED_RVA: 0x50ac464
            get;
        }

        // PORTED_RVA: 0x50ac46c
        public RecyclingViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            var typesNode = global::Extensions.RawNodeExtension.GetNode(descrNode, "recycling_types");
            foreach (var kvp in typesNode)
            {
                RecyclingTypes[kvp.Key] = global::Extensions.RawNodeExtension.GetString(typesNode, kvp.Key, string.Empty);
            }
            var itemsNode = global::Extensions.RawNodeExtension.GetNode(descrNode, "recycling_items");
            foreach (var kvp in itemsNode)
            {
                RecyclingItems[kvp.Key] = new global::Assets.Core.Game.Dialogs.Inventory.Recycling.View.RecyclingItemViewDescription(global::Extensions.RawNodeExtension.GetNode(itemsNode, kvp.Key));
            }
            CanAttemptsCountBeLessThenOne = global::Extensions.RawNodeExtension.GetBool(descrNode, "can_attempts_count_be_less_then_one", false);
        }
    }
}
