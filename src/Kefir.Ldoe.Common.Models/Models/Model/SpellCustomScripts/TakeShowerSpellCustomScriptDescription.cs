// PORTED_CLASS: Models.Model.SpellCustomScripts.TakeShowerSpellCustomScriptDescription
using System.Collections.Generic;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Resource;
using Models.EntitiesAgent;
using Models.InventoryInfoAgent;
using Models.Maths;
using Models.Model.BoolModel;
using Models.Model.Inventories;
using Models.Model.Inventory;
using Models.Model.InventoryInfoAgents;
using Models.Model.InventoryItem;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.Slot;
using Models.Model.Spell;

namespace Models.Model.SpellCustomScripts
{
    public class TakeShowerSpellCustomScriptDescription : SpellCustomScriptDescription
    {
        private IInventoryItemDescription RewardItem { get; }
        private int RewardAmount { get; }

        // PORTED_RVA: 0x8b542c8
        public IInventoryDescription Inventory { get; }

        // PORTED_RVA: 0x8b542d0
        public IInventoryDescription QuickSlotInventory { get; }

        // PORTED_RVA: 0x8b542d8
        public IEnumerable<ISlotDescription> QuickSlots { get; }

        // PORTED_RVA: 0x8b542e0
        public IInventoryItemDescription PriceItem { get; }

        // PORTED_RVA: 0x8b542e8
        public int PriceAmount { get; }

        // PORTED_RVA: 0x8b5421c
        public TakeShowerSpellCustomScriptDescription(
            string id,
            string type,
            IInventoryDescription inventory,
            IInventoryDescription quickSlotInventory,
            IEnumerable<ISlotDescription> quickSlots,
            IInventoryItemDescription priceItem,
            int priceAmount,
            IInventoryItemDescription rewardItem,
            int rewardAmount)
            : base(id, type)
        {
            Inventory = inventory;
            QuickSlotInventory = quickSlotInventory;
            QuickSlots = quickSlots;
            PriceItem = priceItem;
            PriceAmount = priceAmount;
            RewardItem = rewardItem;
            RewardAmount = rewardAmount;
        }

        // PORTED_RVA: 0x8b542f0
        public override bool OnCheckUid(IEntity caster, ISpellDescription spellDescription, int targetUid)
        {
            IEntity target = GetEntitiesAgent(caster)[targetUid];
            return TargetCheck(target) && SelfCheck(caster);
        }

        // PORTED_RVA: 0x8b54528
        private bool SelfCheck(IEntity caster)
        {
            return CheckMetro(caster) && CheckDirtyLevel(caster) && CheckPrice(caster);
        }

        // PORTED_RVA: 0x8b54524
        private bool TargetCheck(IEntity target)
        {
            return CheckOccupied(target);
        }

        // PORTED_RVA: 0x8b54584
        public bool CheckMetro(IEntity caster)
        {
            return !GetIsMetro(caster).Value;
        }

        // PORTED_RVA: 0x8b5463c
        public bool CheckDirtyLevel(IEntity caster)
        {
            return GetDirtyLevel(caster).Amount != 0;
        }

        // PORTED_RVA: 0x8b546f4
        public bool CheckPrice(IEntity caster)
        {
            return GetPriceItemCount(caster, Inventory, QuickSlotInventory, QuickSlots, PriceItem) >= PriceAmount;
        }

        // PORTED_RVA: 0x8b5471c
        public bool CheckOccupied(IEntity target)
        {
            return !GetOccupied(target).Value;
        }

        // PORTED_RVA: 0x8b54974
        private int GetPriceItemCount(
            IEntity entity,
            IInventoryDescription inventory,
            IInventoryDescription quickSlotInventory,
            IEnumerable<ISlotDescription> quickSlots,
            IInventoryItemDescription priceItem)
        {
            int inventoryAmount = GetInventoryInfoAgent(entity, inventory.InfoAgentField).InventoryInfoController[priceItem].Amount;
            IInventory quickInventory = GetInventories(entity)[quickSlotInventory.Id];
            int quickSlotAmount = 0;
            foreach (ISlotDescription slot in quickSlots)
            {
                if (!quickInventory.IsEmpty(slot.Id))
                {
                    IReadOnlySlot readOnlySlot = quickInventory.GetSlot(slot.Id);
                    if (readOnlySlot.ItemDescription == priceItem)
                    {
                        quickSlotAmount += readOnlySlot.Amount;
                    }
                }
            }
            return quickSlotAmount + inventoryAmount;
        }

        // PORTED_RVA: 0x8b554c4
        public override bool OnCheckAir(IEntity caster, ISpellDescription spellDescription)
        {
            return false;
        }

        // PORTED_RVA: 0x8b554cc
        public override bool OnCheckPoint(IEntity caster, ISpellDescription spellDescription, Vector2D point)
        {
            return false;
        }

        // PORTED_RVA: 0x8b554d4
        public override bool OnCheckInventorySlotUid(IEntity caster, ISpellDescription spellDescription, int targetUid, string inventoryId, string slotId)
        {
            return false;
        }

        // PORTED_RVA: 0x8b554dc
        public override bool OnCheckInventorySlotPoint(IEntity caster, ISpellDescription spellDescription, Vector2D point, string inventoryId, string slotId)
        {
            return false;
        }

        // PORTED_RVA: 0x8b552a0
        private IInventoryInfoAgent GetInventoryInfoAgent(IEntity entity, string key)
        {
            return entity.Get<IInventoryInfoAgents>("inventory_info_agents")[key];
        }

        // PORTED_RVA: 0x8b548a4
        private IResource GetDirtyLevel(IEntity entity)
        {
            return entity.Get<IResource>("dirty_level");
        }

        // PORTED_RVA: 0x8b551d0
        private IBoolModel GetOccupied(IEntity entity)
        {
            return entity.Get<IBoolModel>("occupied");
        }

        // PORTED_RVA: 0x8b543e0
        private IEntitiesAgent GetEntitiesAgent(IEntity entity)
        {
            return entity.Get<ISelectedEntitiesAgent>("entities_agent").Value;
        }

        // PORTED_RVA: 0x8b553f4
        private IInventories GetInventories(IEntity entity)
        {
            return entity.Get<IInventories>("inventories");
        }

        // PORTED_RVA: 0x8b547d4
        private IBoolModel GetIsMetro(IEntity entity)
        {
            return entity.Get<IBoolModel>("is_metro");
        }
    }
}
