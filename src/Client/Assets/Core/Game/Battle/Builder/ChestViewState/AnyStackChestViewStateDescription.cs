// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ChestViewState.AnyStackChestViewStateDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder.ChestViewState
{
    public class AnyStackChestViewStateDescription : global::Assets.Core.Game.Battle.Builder.ChestViewState.IChestViewStateDescription, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x4c7b924
        public string Type { get; }
        // PORTED_RVA: 0x4c7b92c
        public string PoolObjectId { get; }

        // PORTED_RVA: 0x4c7b934
        public AnyStackChestViewStateDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Type = global::Extensions.RawNodeExtension.GetString(descrNode, "type", "");
            PoolObjectId = global::Extensions.RawNodeExtension.GetString(descrNode, "pool_object_id", "");
        }
    }
}
