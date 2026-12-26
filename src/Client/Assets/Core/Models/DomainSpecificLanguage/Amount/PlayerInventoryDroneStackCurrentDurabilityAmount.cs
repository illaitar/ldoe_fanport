// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PlayerInventoryDroneStackCurrentDurabilityAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PlayerDrone;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PlayerInventoryDroneStackCurrentDurabilityAmount : Amount
    {
        private readonly string _inventory;
        private readonly int _part;
        private readonly int _cell;

        // PORTED_RVA: 0x47df610
        public PlayerInventoryDroneStackCurrentDurabilityAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", string.Empty);
            _part = descrNode.GetInt("part", 0);
            _cell = descrNode.GetInt("cell", 0);
        }

        // PORTED_RVA: 0x47df704
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            if (!CheckGenerate(entity))
            {
                return 0.0;
            }

            PlayerDroneModel drone = entity.Context.Player.Drone;
            IInventoryCell cell = entity.Context.Player.PlayerInventories.Get(_inventory).InventoryParts[_part].Cells[_cell];
            if (cell.Stack is IDurabilityInventoryStack stack)
            {
                int charge = stack.Durability + drone.CalculateAccumulatedCharge(stack);
                int max = stack.GetMaximumDurability();
                return Math.Max(0, Math.Min(max, charge));
            }
            return 0.0;
        }

        // PORTED_RVA: 0x47dfb20
        private bool CheckGenerate(IEntity entity)
        {
            PlayerDroneModel drone = entity.Context.Player.Drone;
            if (!drone.IsDroneExist())
            {
                return false;
            }

            IInventoryCell cell = entity.Context.Player.PlayerInventories.Get(_inventory).InventoryParts[_part].Cells[_cell];
            if (cell.IsEmpty())
            {
                return false;
            }

            return cell.Stack.GetDescription().Id == drone.CurrentPlayerDroneDescription.DroneStack;
        }
    }
}
