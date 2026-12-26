// PORTED_CLASS: Assets.Core.Game.Battle.Gui.SlotMachine.CombinationVariantDescription
namespace Assets.Core.Game.Battle.Gui.SlotMachine
{
    public class CombinationVariantDescription
    {
        // PORTED_RVA: 0x4c9a6a0
        public global::System.Collections.Generic.List<string> ItemImages { get; }

        // PORTED_RVA: 0x4c9a6a8
        public float DropChance { get; }

        // PORTED_RVA: 0x4c9a6b0
        public CombinationVariantDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            ItemImages = global::Extensions.RawNodeExtension.GetStringList(descrNode, "item_images");
            DropChance = global::Extensions.RawNodeExtension.GetFloat(descrNode, "drop_chance", 0f);
        }
    }
}
