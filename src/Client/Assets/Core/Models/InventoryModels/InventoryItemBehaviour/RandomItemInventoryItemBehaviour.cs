// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryItemBehaviour.RandomItemInventoryItemBehaviour
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour
{
    public class RandomItemInventoryItemBehaviour : InventoryItemBehaviour
    {
        private readonly IList<RandomInventoryItemDescription> _items;
        private readonly string _random;

        // PORTED_RVA: 0x5db3654
        public RandomItemInventoryItemBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _random = descrNode.GetString("random", "");
            _items = new List<RandomInventoryItemDescription>();
            foreach (IDictionary<string, object> itemNode in descrNode.GetNodeList("items"))
            {
                _items.Add(new RandomInventoryItemDescription(itemNode));
            }
        }

        // PORTED_RVA: 0x5db3a78
        public override void Use(Player player, LocationModel location, CharacterModel character, IInventories inventories, References references, IInventoryStack stack)
        {
            StaticResource randomResource = player.Resources.Get<StaticResource>(_random);
            RandomInventoryItemDescription itemDescr = GetItem((long)randomResource.GetAmount());
            randomResource.SetAmount(randomResource.GetAmount() + 1.0);
            if (itemDescr == null)
            {
                return;
            }
            IInventories characterInventories = character.Inventories;
            InventoryStackDescription stackDescr = player.References.InventoryStacks[itemDescr.Item];
            IInventoryStack newStack = FactoryManager.Factory.Build<IInventoryStack>(stackDescr.Type, itemDescr.Item, stackDescr, itemDescr.Data);
            if (!inventories.Add(newStack).Result && characterInventories != inventories)
            {
                characterInventories.Add(newStack);
            }
        }

        // PORTED_RVA: 0x5db3e58
        private RandomInventoryItemDescription GetItem(long seed)
        {
            float totalWeight = 0f;
            foreach (RandomInventoryItemDescription item in _items)
            {
                totalWeight += item.Weight;
            }
            double rand = Rand(seed);
            int count = _items.Count;
            if (count < 1)
            {
                return null;
            }
            float cumulative = 0f;
            for (int i = 0; i < count; i++)
            {
                RandomInventoryItemDescription item = _items[i];
                if (i == count - 1)
                {
                    return item;
                }
                cumulative += item.Weight;
                if (rand <= (double)(cumulative / totalWeight))
                {
                    return item;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5db425c
        private double Rand(long seed)
        {
            double value = Math.Sin(seed) * 4294967296.0;
            if (double.IsPositiveInfinity(value))
            {
                return 0.0;
            }
            return (double)((long)value & 0xFFFF) / 65536.0;
        }
    }
}
