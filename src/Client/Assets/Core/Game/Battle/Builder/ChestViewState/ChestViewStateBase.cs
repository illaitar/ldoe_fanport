// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ChestViewState.ChestViewStateBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder.ChestViewState
{
    public abstract class ChestViewStateBase : global::Assets.Core.Game.Battle.Builder.ChestViewState.IChestViewState, global::Core.Models.Typed.ITyped
    {
        protected global::Assets.Core.Models.Builder.Building.IContainerFurnitureBuilding _chest;
        // PORTED_RVA: 0x4c7ba00
        public string Type { get; }

        // PORTED_RVA: 0x4c7b5d0
        protected ChestViewStateBase(global::Assets.Core.Models.Builder.Building.IContainerFurnitureBuilding chest, global::Assets.Core.Game.Battle.Builder.ChestViewState.IChestViewStateDescription description)
        {
            _chest = chest;
        }

        public abstract global::System.Collections.Generic.IEnumerable<string> GetPoolObjectIds();
    }
}
