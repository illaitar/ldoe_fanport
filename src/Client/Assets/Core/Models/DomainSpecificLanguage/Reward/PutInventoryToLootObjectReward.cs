// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PutInventoryToLootObjectReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PutInventoryToLootObjectReward : Reward
    {
        private readonly string _lootObject;

        // PORTED_RVA: 0x470bac8
        public PutInventoryToLootObjectReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _lootObject = descrNode.GetString("loot_object", "");
        }

        // PORTED_RVA: 0x470bb54
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)arguments.GetObject("location");
            LootObjectModel lootObject = GetLootObject(location.LootObjects);
            if (lootObject != null)
            {
                IInventories targetInventories = lootObject.Inventories;
                foreach (IInventories sourceInventories in GetInventoriesList(entity, arguments))
                {
                    PutInventoriesItemsToEmptyCells(sourceInventories, targetInventories);
                    sourceInventories.ClearCells();
                }
            }

            AfterAward(entity, arguments);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x470cde8
        protected virtual void AfterAward(IEntity entity, IArguments arguments)
        {
        }

        // PORTED_RVA: 0x470cdec
        protected virtual IEnumerable<IInventories> GetInventoriesList(IEntity entity, IArguments arguments)
        {
            List<IInventories> list = new List<IInventories>();
            CharacterModel character = (CharacterModel)arguments.GetEntity("character");
            if (character != null)
            {
                list.Add(character.GetProperty<Inventories>("inventories"));
                list.Add(character.GetProperty<Inventories>("equip"));
            }

            return list;
        }

        // PORTED_RVA: 0x470bfd8
        private LootObjectModel GetLootObject(IEnumerable<LootObjectModel> lootObjects)
        {
            foreach (LootObjectModel lootObject in lootObjects)
            {
                if (lootObject.Id == _lootObject)
                {
                    return lootObject;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x470c2a0
        private void PutInventoriesItemsToEmptyCells(IInventories inventoriesFrom, IInventories inventoriesTo)
        {
            Dictionary<IInventoryCell, int> fromCells = new Dictionary<IInventoryCell, int>();
            foreach (IInventory inventory in inventoriesFrom.InventoryParts)
            {
                int index = 0;
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        fromCells.Add(cell, index);
                    }

                    index++;
                }
            }

            Dictionary<IInventoryCell, int> toCells = new Dictionary<IInventoryCell, int>();
            foreach (IInventory inventory in inventoriesTo.InventoryParts)
            {
                int index = 0;
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (cell.IsEmpty())
                    {
                        toCells.Add(cell, index);
                    }

                    index++;
                }
            }

            foreach (KeyValuePair<IInventoryCell, int> fromPair in fromCells)
            {
                foreach (KeyValuePair<IInventoryCell, int> toPair in toCells)
                {
                    if (inventoriesFrom.CheckDragItemTo(fromPair.Key, toPair.Key))
                    {
                        inventoriesFrom.DragItemTo(fromPair.Key.InventoryIndex, fromPair.Value, inventoriesTo, toPair.Key.InventoryIndex, toPair.Value);
                    }
                }
            }
        }
    }
}
