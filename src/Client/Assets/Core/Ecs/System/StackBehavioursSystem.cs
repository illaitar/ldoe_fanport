// PORTED_CLASS: Assets.Core.Ecs.System.StackBehavioursSystem
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Transport;

namespace Assets.Core.Ecs.System
{
    public sealed class StackBehavioursSystem : RateSystem<CharacterModel>
    {
        private readonly EntityContext _context;
        private readonly HashSet<IInventories> _updatedInventories = new HashSet<IInventories>();

        // PORTED_RVA: 0x5b656b8
        public StackBehavioursSystem(EntityContext context)
            : base("stack_behaviours", 1f)
        {
            _context = context;
        }

        // PORTED_RVA: 0x5b65790
        public void Init()
        {
            foreach (TransportModel item in _context.Player.Transport.GetAllTransport())
            {
                RegisterInventories(item.Slots);
                RegisterInventories(item.DragBoxInventories);
            }
        }

        // PORTED_RVA: 0x5b65c04
        public void Dispose()
        {
            foreach (TransportModel item in _context.Player.Transport.GetAllTransport())
            {
                UnregisterInventories(item.Slots);
                UnregisterInventories(item.DragBoxInventories);
            }
        }

        // PORTED_RVA: 0x5b65a74
        public void RegisterInventories(IInventories inventories)
        {
            InitStackBehaviours(inventories);
            inventories.StackAdded += OnStackAdded;
            inventories.StackRemoved += OnStackRemoved;
        }

        // PORTED_RVA: 0x5b65ee8
        public void UnregisterInventories(IInventories inventories)
        {
            inventories.StackAdded -= OnStackAdded;
            inventories.StackRemoved -= OnStackRemoved;
            DisposeStackBehaviours(inventories);
        }

        // PORTED_RVA: 0x5b66ab0
        protected override void Update(CharacterModel item, double deltaTime)
        {
            UpdateStackBehaviours(deltaTime);
        }

        // PORTED_RVA: 0x5b6707c
        protected override void OnItemAdded(CharacterModel item)
        {
            base.OnItemAdded(item);
            InitStackBehaviours(item.Equip);
            InitStackBehaviours(item.Inventories);
            InitStackBehaviours(item.DragBox);
            item.DragBox.StackAdded += OnStackAdded;
            item.DragBox.StackRemoved += OnStackRemoved;
        }

        // PORTED_RVA: 0x5b67260
        protected override void OnItemRemoved(CharacterModel item)
        {
            base.OnItemRemoved(item);
            DisposeStackBehaviours(item.Equip);
            DisposeStackBehaviours(item.Inventories);
            DisposeStackBehaviours(item.DragBox);
            item.DragBox.StackAdded -= OnStackAdded;
            item.DragBox.StackRemoved -= OnStackRemoved;
        }

        // PORTED_RVA: 0x5b67444
        private void OnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            stack.InitBehaviours(_context, cell.Entity);
        }

        // PORTED_RVA: 0x5b67578
        private static void OnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            stack.DisposeBehaviours(cell.Entity);
        }

        // PORTED_RVA: 0x5b66080
        private void InitStackBehaviours(IInventories inventories)
        {
            foreach (IInventoryCell cell in inventories.Cells)
            {
                if (!cell.IsEmpty())
                {
                    cell.Stack.InitBehaviours(_context, cell.Entity);
                }
            }
            _updatedInventories.Add(inventories);
        }

        // PORTED_RVA: 0x5b6659c
        private void DisposeStackBehaviours(IInventories inventories)
        {
            foreach (IInventoryCell cell in inventories.Cells)
            {
                if (!cell.IsEmpty())
                {
                    cell.Stack.DisposeBehaviours(cell.Entity);
                }
            }
            _updatedInventories.Remove(inventories);
        }

        // PORTED_RVA: 0x5b66ab4
        private void UpdateStackBehaviours(double deltaTime)
        {
            foreach (IInventories updatedInventory in _updatedInventories)
            {
                foreach (IInventoryCell cell in updatedInventory.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        cell.Stack.UpdateBehaviours(_context, cell, deltaTime);
                    }
                }
            }
        }
    }
}
