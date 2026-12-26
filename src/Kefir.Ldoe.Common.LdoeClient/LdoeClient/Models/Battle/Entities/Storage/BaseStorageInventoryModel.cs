// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Storage.BaseStorageInventoryModel
using System;
using LdoeClient.Models.Inventories;
using Models.Model.RentedStorage;

namespace LdoeClient.Models.Battle.Entities.Storage
{
    public abstract class BaseStorageInventoryModel : IStorageInventoryModel
    {
        // PORTED_RVA: 0x8a4e744
        // PORTED_RVA: 0x8a4e7f4
        public event Action<IStorageInventoryModel> Subscribed;

        // PORTED_RVA: 0x8a4e8a4
        // PORTED_RVA: 0x8a4e954
        public event Action<IStorageInventoryModel> Unsubscribed;

        // PORTED_RVA: 0x8a4ea04
        // PORTED_RVA: 0x8a4eaa0
        public event Action Renewed;

        // PORTED_RVA: 0x8a4eb3c
        // PORTED_RVA: 0x8a4ebd8
        public event Action Expired;

        public abstract bool IsPermanent { get; }

        // PORTED_RVA: 0x8a4ed4c
        public IRentedStorage Storage { get; }

        // PORTED_RVA: 0x8a4ed54
        public IInventoryModel Inventory { get; }

        public int Index { get; }

        public abstract bool HasPlan { get; }
        public abstract long ExpirationTs { get; }
        public abstract long TimeLeft { get; }
        public abstract string OwnerTagName { get; }

        // PORTED_RVA: 0x8a4ec74
        protected BaseStorageInventoryModel(IRentedStorage storage, IInventoryModel inventory, int index)
        {
            Storage = storage;
            Inventory = inventory;
            Index = index;
        }

        // PORTED_RVA: 0x8a4eccc
        protected void CallSubscribed()
        {
            Subscribed?.Invoke(this);
        }

        // PORTED_RVA: 0x8a4ecec
        protected void CallUnsubscribed()
        {
            Unsubscribed?.Invoke(this);
        }

        // PORTED_RVA: 0x8a4ed0c
        protected void CallRenewed()
        {
            Renewed?.Invoke();
        }

        // PORTED_RVA: 0x8a4ed28
        protected void CallExpired()
        {
            Expired?.Invoke();
        }

        // PORTED_RVA: 0x8a4ed44
        public virtual void AddListeners()
        {
        }

        // PORTED_RVA: 0x8a4ed48
        public virtual void RemoveListeners()
        {
        }
    }
}
