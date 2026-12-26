// PORTED_CLASS: Models.Systems.TargetInputSystem
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.System;
using Models.EntitiesAgent;
using Models.Maths;
using Models.Model.BattleInputContainer;
using Models.Model.Inventories;
using Models.Model.Inventory;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.TargetInput;
using Models.Utils;

namespace Models.Systems
{
    public class TargetInputSystem : UpdateSystem<TargetInputSystemDescription>
    {
        // PORTED_RVA: 0x8a8fd10
        public TargetInputSystem(string id, TargetInputSystemDescription description, IEntityContext context)
            : base(id, description, context)
        {
        }

        // PORTED_RVA: 0x8a8fd80
        protected override void Tick(ITick tick)
        {
            foreach (IEntity entity in _entities)
            {
                TargetInputHandle(entity);
            }
        }

        // PORTED_RVA: 0x8a90020
        private void TargetInputHandle(IEntity entity)
        {
            IBattleInputContainer battleInputContainer = GetBattleInputContainer(entity);
            BattleInput input = battleInputContainer.Input;
            ClearTargetInput(entity);
            if (!battleInputContainer.ContainsNewInput || !input.SpellCastInput)
            {
                return;
            }
            if (input.TargetType == 3)
            {
                if (!input.IsInventoryItemSpell)
                {
                    PointTargetInputHandle(entity, input.TargetPoint);
                }
                else
                {
                    InventorySlotPointTargetInputHandle(entity, input.TargetPoint, input.SpellCastInventoryId, input.SpellCastSlotId);
                }
            }
            else if (input.TargetType == 2)
            {
                if (!input.IsInventoryItemSpell)
                {
                    IndexTargetInputHandle(entity, input.TargetUid);
                }
                else
                {
                    InventorySlotIndexTargetInputHandle(entity, input.TargetUid, input.SpellCastInventoryId, input.SpellCastSlotId);
                }
            }
            else if (input.TargetType == 1)
            {
                AirInputHandle(entity);
            }
        }

        // PORTED_RVA: 0x8a90384
        private void AirInputHandle(IEntity entity)
        {
            GetTargetInput(entity).SetAirTarget();
        }

        // PORTED_RVA: 0x8a90548
        private void IndexTargetInputHandle(IEntity entity, int index)
        {
            if (CheckIndexTargetValidation(entity, index))
            {
                GetTargetInput(entity).SetIndexTarget(index);
            }
        }

        // PORTED_RVA: 0x8a90738
        private void PointTargetInputHandle(IEntity entity, Vector2D point)
        {
            GetTargetInput(entity).SetPointTarget(point);
        }

        // PORTED_RVA: 0x8a90430
        private void InventorySlotIndexTargetInputHandle(IEntity entity, int index, string inventoryId, string slotId)
        {
            if (CheckIndexTargetValidation(entity, index) && CheckInventoryItemValidation(entity, inventoryId, slotId))
            {
                GetTargetInput(entity).SetInventorySlotIndexTarget(index, inventoryId, slotId);
            }
        }

        // PORTED_RVA: 0x8a9062c
        private void InventorySlotPointTargetInputHandle(IEntity entity, Vector2D point, string inventoryId, string slotId)
        {
            if (CheckInventoryItemValidation(entity, inventoryId, slotId))
            {
                GetTargetInput(entity).SetInventorySlotPointTarget(point, inventoryId, slotId);
            }
        }

        // PORTED_RVA: 0x8a908cc
        private bool CheckIndexTargetValidation(IEntity entity, int index)
        {
            return GetEntitiesAgent(entity).Contains(index);
        }

        // PORTED_RVA: 0x8a90980
        private bool CheckInventoryItemValidation(IEntity entity, string inventoryId, string slotId)
        {
            IInventories inventories = GetInventories(entity);
            if (!string.IsNullOrEmpty(inventoryId) && !string.IsNullOrEmpty(slotId) && inventories.TryGetValue(inventoryId, out IInventory inventory) && inventory.Contains(slotId))
            {
                return !inventory.IsEmpty(slotId);
            }
            return false;
        }

        // PORTED_RVA: 0x8a902d8
        private void ClearTargetInput(IEntity entity)
        {
            GetTargetInput(entity).Clear();
        }

        // PORTED_RVA: 0x8a90208
        private IBattleInputContainer GetBattleInputContainer(IEntity entity)
        {
            return entity.Get<IBattleInputContainer>("battle_input_container");
        }

        // PORTED_RVA: 0x8a90b18
        private IEntitiesAgent GetEntitiesAgent(IEntity entity)
        {
            return entity.Get<ISelectedEntitiesAgent>("entities_agent").Value;
        }

        // PORTED_RVA: 0x8a907fc
        private ITargetInput GetTargetInput(IEntity entity)
        {
            return entity.Get<ITargetInput>("target_input");
        }

        // PORTED_RVA: 0x8a90c5c
        private IInventories GetInventories(IEntity entity)
        {
            return entity.Get<IInventories>("inventories");
        }
    }
}
