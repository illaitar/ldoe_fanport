// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ChestViewState.StacksChestViewStateDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder.ChestViewState
{
    public class StacksChestViewStateDescription : global::Assets.Core.Game.Battle.Builder.ChestViewState.IChestViewStateDescription, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x4c7c224
        public string Type { get; }
        // PORTED_RVA: 0x4c7c22c
        public global::System.Collections.Generic.Dictionary<string, string> Stacks { get; }

        // PORTED_RVA: 0x4c7c234
        public StacksChestViewStateDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Type = global::Extensions.RawNodeExtension.GetString(descrNode, "type", "");
            Stacks = new global::System.Collections.Generic.Dictionary<string, string>();
            foreach (global::System.Collections.Generic.IDictionary<string, object> node in global::Extensions.RawNodeExtension.GetNodeList(descrNode, "stacks"))
            {
                Stacks.Add(
                    global::Extensions.RawNodeExtension.GetString(node, "stack_id", ""),
                    global::Extensions.RawNodeExtension.GetString(node, "pool_object_id", "")
                );
            }
        }
    }
}
