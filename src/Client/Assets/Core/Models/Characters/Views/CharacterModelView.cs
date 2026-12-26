// PORTED_CLASS: Assets.Core.Models.Characters.Views.CharacterModelView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Characters.Views
{
    public class CharacterModelView
    {
        public Selection<DurabilityParams> EquipmentDurability = new Selection<DurabilityParams>();
        private readonly EntityContext _context;

        // PORTED_RVA: 0x5e4d714
        // PORTED_RVA: 0x5e4d7c4
        public event Action<TagInventoryCell> OnEquipmentChanged;

        // PORTED_RVA: 0x5e4d874
        // PORTED_RVA: 0x5e4d910
        public event Action WeaponUpdated;

        // PORTED_RVA: 0x5e4d9ac
        // PORTED_RVA: 0x5e4da48
        public event Action UpdateBodyParts;

        // PORTED_RVA: 0x5e4dae4
        public CharacterModel Model { get; }

        // PORTED_RVA: 0x5e4daec
        public Dictionary<string, TagInventoryCell> Equip => Model.TaggedEquip;

        // PORTED_RVA: 0x5e4db04
        public CharacterSkinsView SkinsView { get; }

        // PORTED_RVA: 0x5e4db0c
        public CharacterModelView(EntityContext context, CharacterModel model)
        {
            _context = context;
            Model = model;
            SkinsView = new CharacterSkinsView(_context, Model);

            Model.Skins.Changed += OnUpdateBodyParts;
            Model.Inventories.InventoryChanged += OnInventoriesChanged;

            foreach (TagInventoryCell cell in Model.TaggedEquip.Values)
            {
                cell.StackAdded += EquipCellOnStackAdded;
                cell.StackRemoved += EquipCellOnStackRemoved;
                if (!cell.IsEmpty() && cell.Stack is IDurabilityInventoryStack durabilityStack)
                {
                    durabilityStack.DurabilityChanged += StackOnDurabilityChanged;
                }
            }
        }

        // PORTED_RVA: 0x5e4e0f8
        public void OnUpdateBodyParts()
        {
            UpdateBodyParts?.Invoke();
        }

        // PORTED_RVA: 0x5e4e114
        private void StackOnDurabilityChanged(IDurabilityInventoryStack stack, int oldDurability, int newDurability)
        {
            foreach (KeyValuePair<string, TagInventoryCell> pair in Model.TaggedEquip)
            {
                if (pair.Value.Stack == stack)
                {
                    EquipmentDurability.Item = new DurabilityParams
                    {
                        Type = pair.Key,
                        Stack = stack,
                        OldAmount = oldDurability,
                        NewAmount = newDurability,
                    };
                }
            }
        }

        // PORTED_RVA: 0x5e4e34c
        private void EquipCellOnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            SendEquippedSetEvent();
            if (stack is IDurabilityInventoryStack durabilityStack)
            {
                durabilityStack.DurabilityChanged += StackOnDurabilityChanged;
            }

            OnEquipmentChanged?.Invoke((TagInventoryCell)cell);
        }

        // PORTED_RVA: 0x5e4e4cc
        private void SendEquippedSetEvent()
        {
            Dictionary<string, string> equippedItems = Model.TaggedEquip.Keys
                .Where(equipKey => Model.TaggedEquip[equipKey].Stack != null)
                .ToDictionary(equipKey => equipKey, equipKey => Model.TaggedEquip[equipKey].Stack.Id);
            _context.ModelView.GameEventsManager.TriggerEvent(new EquippedSetEventData(equippedItems, Model.AvatarDescription.Id));
        }

        // PORTED_RVA: 0x5e4e724
        private void OnInventoriesChanged(IInventories inventories)
        {
            if (Model.IsPlayerCreated)
            {
                _context.ModelView.GameEventsManager.TriggerEvent(new PlayerInventoryEventData(inventories));
            }
        }

        // PORTED_RVA: 0x5e4e7c4
        private void EquipCellOnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            if (stack is IDurabilityInventoryStack durabilityStack)
            {
                durabilityStack.DurabilityChanged -= StackOnDurabilityChanged;
            }

            OnEquipmentChanged?.Invoke((TagInventoryCell)cell);
        }

        // PORTED_RVA: 0x5e4e940
        public TagInventoryCell GetEquipCell(string tag)
        {
            return Model.TaggedEquip[tag];
        }

        // PORTED_RVA: 0x5e4e9a0
        public void CallWeaponUpdated()
        {
            WeaponUpdated?.Invoke();
        }

        // PORTED_RVA: 0x5e4e9bc
        public void Dispose()
        {
            foreach (TagInventoryCell cell in Model.TaggedEquip.Values)
            {
                if (!cell.IsEmpty() && cell.Stack is IDurabilityInventoryStack durabilityStack)
                {
                    durabilityStack.DurabilityChanged -= StackOnDurabilityChanged;
                }

                cell.StackAdded -= EquipCellOnStackAdded;
                cell.StackRemoved -= EquipCellOnStackRemoved;
            }

            Model.Skins.Changed -= OnUpdateBodyParts;
            Model.Inventories.InventoryChanged -= OnInventoriesChanged;
            UpdateBodyParts = null;
            OnEquipmentChanged = null;
        }
    }
}
