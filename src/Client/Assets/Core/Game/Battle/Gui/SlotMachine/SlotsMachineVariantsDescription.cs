// PORTED_CLASS: Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineVariantsDescription
namespace Assets.Core.Game.Battle.Gui.SlotMachine
{
    public sealed class SlotsMachineVariantsDescription
    {
        // PORTED_RVA: 0x4ca1420
        public global::System.Collections.Generic.Dictionary<int, global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineVariantViewDescription> Variants { get; }

        // PORTED_RVA: 0x4ca1428
        public SlotsMachineVariantsDescription(global::System.Collections.Generic.IDictionary<string, object> variants)
        {
            Variants = new global::System.Collections.Generic.Dictionary<int, global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineVariantViewDescription>();
            foreach (global::System.Collections.Generic.KeyValuePair<string, object> pair in variants)
            {
                Variants[int.Parse(pair.Key)] = new global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineVariantViewDescription((global::System.Collections.Generic.IDictionary<string, object>)pair.Value);
            }
        }

        // PORTED_RVA: 0x4c9f4c0
        public global::System.ValueTuple<global::System.Collections.Generic.Dictionary<int, int>, int> GetVariantsWeights(global::Assets.Core.Models.Users.Player player, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::System.Collections.Generic.Dictionary<int, int> weights = new global::System.Collections.Generic.Dictionary<int, int>(Variants.Count);
            int totalWeight = 0;
            foreach (global::System.Collections.Generic.KeyValuePair<int, global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineVariantViewDescription> pair in Variants)
            {
                int weight = (int)player.References.Amounts[pair.Value.AmountId].Amount.Generate(player, arguments);
                totalWeight += weight;
                weights[pair.Key] = weight;
            }
            return new global::System.ValueTuple<global::System.Collections.Generic.Dictionary<int, int>, int>(weights, totalWeight);
        }

        // PORTED_RVA: 0x4ca17fc
        public static int GetVariantIdByTarget(float targetWeight, global::System.Collections.Generic.Dictionary<int, int> variantWeights)
        {
            int currentWeight = 0;
            foreach (global::System.Collections.Generic.KeyValuePair<int, int> pair in variantWeights)
            {
                currentWeight += pair.Value;
                if (currentWeight >= targetWeight)
                {
                    return pair.Key;
                }
            }
            global::System.Collections.Generic.List<int> keys = new global::System.Collections.Generic.List<int>(variantWeights.Keys);
            return keys[global::UnityEngine.Random.Range(0, keys.Count)];
        }
    }
}
