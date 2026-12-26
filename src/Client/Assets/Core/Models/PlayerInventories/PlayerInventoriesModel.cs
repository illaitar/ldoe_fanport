// PORTED_CLASS: Assets.Core.Models.PlayerInventories.PlayerInventoriesModel
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class PlayerInventoriesModel : IModel, ISerializableObject, IEnumerable<KeyValuePair<string, IInventories>>, IEnumerable
    {
        private readonly Dictionary<string, IInventories> _inventories = new Dictionary<string, IInventories>();

        // PORTED_RVA: 0x5c9c4ac
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c9c4b4
        public PlayerInventoriesModel(IEntity player, References references, IDictionary<string, object> initNode)
        {
            foreach (KeyValuePair<string, PlayerInventoryDescription> pair in references.PlayerInventoryDescriptions)
            {
                PlayerInventoryDescription description = pair.Value;
                Inventories inventories = new Inventories(player, description.Owned, initNode.TryGetNode(description.Id));
                if (inventories.InventoryParts.Count == 0)
                {
                    InventoryDescription inventoryDescription = references.Inventories[description.Inventory];
                    Inventory inventory = new Inventory(player, description.Inventory, 0, inventoryDescription, inventories.Owned, EmptyRaw.Default);
                    inventories.AddInventory(inventory);
                    inventories.SetAdditionalItemInCell(inventory.Description.AdditionalCellsCount);
                }

                inventories.InventoryChanged += OnInventoriesChanged;
                _inventories.Add(description.Id, inventories);
            }
        }

        // PORTED_RVA: 0x5c9c8f4
        private void OnInventoriesChanged(IInventories inventories)
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5c9c248
        public IInventories Get(string id)
        {
            return _inventories[id];
        }

        // PORTED_RVA: 0x5c9c9bc
        public bool TryGetInventory(string id, out IInventories inventory)
        {
            return _inventories.TryGetValue(id, out inventory);
        }

        // PORTED_RVA: 0x5c9ca24
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool nextValue = false;
            foreach (KeyValuePair<string, IInventories> pair in _inventories)
            {
                if (nextValue)
                {
                    writer.NextValue();
                }

                writer.WriteKeyValue(pair.Key, pair.Value);
                nextValue = true;
            }

            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5c9cd24
        public IEnumerable<IInventories> GetInventories()
        {
            return _inventories.Values;
        }

        // PORTED_RVA: 0x5c9cd74
        public IEnumerator<KeyValuePair<string, IInventories>> GetEnumerator()
        {
            return _inventories.GetEnumerator();
        }

        // PORTED_RVA: 0x5c9ce08
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
