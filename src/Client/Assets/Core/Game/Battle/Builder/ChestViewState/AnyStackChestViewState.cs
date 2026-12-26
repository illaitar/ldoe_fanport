// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ChestViewState.AnyStackChestViewState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder.ChestViewState
{
    public class AnyStackChestViewState : global::Assets.Core.Game.Battle.Builder.ChestViewState.ChestViewStateBase
    {
        private readonly global::Assets.Core.Game.Battle.Builder.ChestViewState.AnyStackChestViewStateDescription _description;

        // PORTED_RVA: 0x4c7b58c
        public AnyStackChestViewState(global::Assets.Core.Models.Builder.Building.IContainerFurnitureBuilding chest, global::Assets.Core.Game.Battle.Builder.ChestViewState.AnyStackChestViewStateDescription description)
            : base(chest, description)
        {
            _description = description;
        }

        // PORTED_RVA: 0x4c7b600
        public override global::System.Collections.Generic.IEnumerable<string> GetPoolObjectIds()
        {
            if (_chest != null && !_chest.Inventories.IsEmpty())
            {
                yield return _description.PoolObjectId;
            }
        }
    }
}
