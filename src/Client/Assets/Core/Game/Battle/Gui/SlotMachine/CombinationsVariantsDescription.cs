// PORTED_CLASS: Assets.Core.Game.Battle.Gui.SlotMachine.CombinationsVariantsDescription
namespace Assets.Core.Game.Battle.Gui.SlotMachine
{
    public class CombinationsVariantsDescription
    {
        // PORTED_RVA: 0x4c9a78c
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.SlotMachine.CombinationVariantDescription> CombinationVariants { get; }

        // PORTED_RVA: 0x4c9a794
        public CombinationsVariantsDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            global::System.Collections.Generic.IList<object> array = global::Extensions.RawNodeExtension.GetArray(descrNode, "combination_variants");
            int count = array.Count;
            CombinationVariants = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.SlotMachine.CombinationVariantDescription>(count);
            for (int i = 0; i < count; i++)
            {
                CombinationVariants.Add(new global::Assets.Core.Game.Battle.Gui.SlotMachine.CombinationVariantDescription(global::Extensions.RawNodeExtension.GetNode(array, i)));
            }
        }
    }
}
