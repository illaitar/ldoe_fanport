using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Assets.Core.Any;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.WeaponSlots;
using Client.Models.References;

namespace Assets.Core.Models.InventoryModels
{
    public class InventoryDB : IPagedSerializableObject, ISerializableObject, IInventoryDB
    {
        private readonly Dictionary<ValueTuple<string, string>, InventoryDBItem> DB = new Dictionary<ValueTuple<string, string>, InventoryDBItem>();
        private readonly StringBuilder _slotsBuilder = new StringBuilder();
        private int _pagesCounter;
        private List<int> _hashes = new List<int>();
        private readonly ITsNow _tsNow;

        public bool IsSerializable => true;

        public bool HasNextPage => _pagesCounter < DB.Count;

        public InventoryDB(ITsNow tsNow)
        {
            _tsNow = tsNow;
        }

        public void ResetPagesCounter()
        {
            _pagesCounter = 0;
        }

        public bool SerializeNextPage(ISerializeWriter writer, int pageSize)
        {
            writer.WriteDictionaryStart();
            int count = DB.Count;
            int idx = 0;
            int written = 0;
            foreach (InventoryDBItem item in DB.Values)
            {
                if (idx++ < _pagesCounter)
                {
                    continue;
                }
                if (written >= pageSize)
                {
                    break;
                }
                writer.WriteKeyValue(item.Index, item);
                written++;
                if (written < pageSize && _pagesCounter + written < count)
                {
                    writer.NextValue();
                }
            }
            _pagesCounter += written;
            writer.WriteDictionaryEnd();
            return _pagesCounter < count;
        }

        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            int count = DB.Count;
            int idx = 0;
            foreach (InventoryDBItem item in DB.Values)
            {
                writer.WriteKeyValue(item.Index, item);
                if (idx < count - 1)
                {
                    writer.NextValue();
                }
                idx++;
            }
            writer.WriteDictionaryEnd();
        }

        public void Add(IInventoryStack stack)
        {
            if (IsUnsuitable(stack))
            {
                return;
            }
            int hashCode = RuntimeHelpers.GetHashCode(stack);
            if (_hashes.Contains(hashCode))
            {
                return;
            }
            _hashes.Add(hashCode);
            string stackSlots = GetStackSlots(stack);
            ValueTuple<string, string> key = new ValueTuple<string, string>(stack.Id, stackSlots);
            if (!DB.TryGetValue(key, out InventoryDBItem item))
            {
                item = new InventoryDBItem
                {
                    Index = DB.Values.Count.ToString(),
                    Slots = stackSlots
                };
            }
            item.id = stack.Id;
            item.Amount += stack.GetAmount();
            if (stack is IDurabilityInventoryStack durabilityStack)
            {
                item.Count += (float)durabilityStack.Durability / (float)durabilityStack.GetMaximumDurability();
            }
            DB[new ValueTuple<string, string>(stack.Id, stackSlots)] = item;
        }

        public void Add(IShopInboxItem inboxItem)
        {
            int hashCode = RuntimeHelpers.GetHashCode(inboxItem);
            if (_hashes.Contains(hashCode))
            {
                return;
            }
            _hashes.Add(hashCode);
            string stackSlots = GetStackSlots(inboxItem);
            ValueTuple<string, string> key = new ValueTuple<string, string>(inboxItem.Description.StackId, stackSlots);
            if (!DB.TryGetValue(key, out InventoryDBItem item))
            {
                item = new InventoryDBItem
                {
                    Index = DB.Values.Count.ToString(),
                    Slots = stackSlots
                };
            }
            item.id = inboxItem.Description.StackId;
            item.Amount += inboxItem.Count;
            if (References.Instance.InventoryStacks[inboxItem.Description.StackId] is DurabilityInventoryStackDescription)
            {
                item.Count += 1f;
            }
            DB[new ValueTuple<string, string>(inboxItem.Description.StackId, stackSlots)] = item;
        }

        private bool IsUnsuitable(IInventoryStack stack)
        {
            if (stack.BehavioursData == null)
            {
                return false;
            }
            if (!stack.BehavioursData.TryGetValue("ts", out IResource resource))
            {
                return false;
            }
            return resource.GetAmount() <= _tsNow.Now;
        }

        private string GetStackSlots(IInventoryStack stack)
        {
            _slotsBuilder.Clear();
            if (stack is WeaponInventoryStack weaponStack)
            {
                for (int i = 0; i < weaponStack.Description.Slots.Count; i++)
                {
                    string slotId = weaponStack.Description.Slots[i];
                    WeaponSlot value = weaponStack.Slots.First((KeyValuePair<string, WeaponSlot> w) => w.Key == slotId).Value;
                    _slotsBuilder.Append("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ"[value.CurrentModuleIndex]);
                }
                return _slotsBuilder.ToString();
            }
            return string.Empty;
        }

        private string GetStackSlots(IShopInboxItem inboxItem)
        {
            if (inboxItem is ShopInboxWeaponStackItem weaponItem)
            {
                return weaponItem.Slots;
            }
            return string.Empty;
        }

        public string[] GetJSONStrings(int maxPageSize)
        {
            List<string> list = new List<string>();
            CustomStringBuilder stringBuilder = new CustomStringBuilder(500);
            JsonWriter jsonWriter = new JsonWriter(stringBuilder);
            while (jsonWriter.Clear() && jsonWriter.PagedWriteValue(this, maxPageSize))
            {
                list.Add(jsonWriter.GetString());
            }
            return list.ToArray();
        }
    }
}
