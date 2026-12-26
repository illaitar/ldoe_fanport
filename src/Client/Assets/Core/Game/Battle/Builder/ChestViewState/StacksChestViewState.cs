// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ChestViewState.StacksChestViewState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder.ChestViewState
{
    public class StacksChestViewState : global::Assets.Core.Game.Battle.Builder.ChestViewState.ChestViewStateBase
    {
        private readonly global::Assets.Core.Game.Battle.Builder.ChestViewState.StacksChestViewStateDescription _description;

        // PORTED_RVA: 0x4c7ba08
        public StacksChestViewState(global::Assets.Core.Models.Builder.Building.IContainerFurnitureBuilding chest, global::Assets.Core.Game.Battle.Builder.ChestViewState.StacksChestViewStateDescription description)
            : base(chest, description)
        {
            _description = description;
        }

        // PORTED_RVA: 0x4c7ba4c
        public override global::System.Collections.Generic.IEnumerable<string> GetPoolObjectIds()
        {
            if (_chest == null || _chest.Inventories.IsEmpty())
            {
                yield break;
            }

            foreach (global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack in _chest.Inventories.Stacks)
            {
                if (_description.Stacks.TryGetValue(stack.Id, out string poolObjectId))
                {
                    yield return poolObjectId;
                }
            }
        }
    }
}
