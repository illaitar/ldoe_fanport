// PORTED_CLASS: Assets.Core.Models.Effect.StackEffect
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Effect
{
    public class StackEffect : TickEffect
    {
        protected readonly CharacterModel _character;
        protected readonly InventoryStackEffectDescription _effectDescription;
        private bool _noStacks;

        // PORTED_RVA: 0x5dee6bc
        public StackEffect(IEntity entity, InventoryStackEffectDescription effectDescription)
            : base(entity, effectDescription)
        {
            _character = (CharacterModel)entity;
            _effectDescription = effectDescription;
        }

        // PORTED_RVA: 0x5dee798
        public StackEffect(IEntity entity, InventoryStackEffectDescription effectDescription, IDictionary<string, object> initNode)
            : base(entity, effectDescription, initNode)
        {
            _character = (CharacterModel)entity;
            _effectDescription = effectDescription;
        }

        // PORTED_RVA: 0x5dee92c
        protected override void OnStart()
        {
            base.OnStart();
            _character.Inventories.InventoryChanged += OnInventoryChanged;
        }

        // PORTED_RVA: 0x5deeb08
        protected override void OnStop()
        {
            base.OnStop();
            _character.Inventories.InventoryChanged -= OnInventoryChanged;
        }

        // PORTED_RVA: 0x5df1654
        private void OnInventoryChanged(IInventories inventories)
        {
            _noStacks = GetInventoryCells(_character).Count == 0;
        }

        // PORTED_RVA: 0x5df16b0
        protected override bool GetOverState()
        {
            return _noStacks;
        }

        // PORTED_RVA: 0x5def09c
        protected List<IInventoryCell> GetInventoryCells(CharacterModel character)
        {
            return character.Inventories.InventoryParts
                .SelectMany(inventoryPart => inventoryPart.Cells, (inventoryPart, cell) => new { inventoryPart, cell })
                .Where(x => !x.cell.IsEmpty() && _effectDescription.Stacks.Contains(x.cell.Stack.Id) && x.cell.Stack is IDurabilityInventoryStack)
                .Select(x => x.cell)
                .ToList();
        }
    }
}
