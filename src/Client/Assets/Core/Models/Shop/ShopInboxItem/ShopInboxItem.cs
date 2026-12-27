// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public abstract class ShopInboxItem : IShopInboxItem, IModel, ISerializableObject
    {
        protected readonly ShopInboxItemGroupDescription _groupDescription;
        protected readonly ShopInboxItemDescription _description;
        protected readonly DoublePrivate _startTs;
        protected readonly IntPrivate _privateCount;

        // PORTED_RVA: 0x5bcf81c
        // PORTED_RVA: 0x5bcf8b8
        public event ShopInboxItemHandler Changed;

        // PORTED_RVA: 0x5bcf954
        // PORTED_RVA: 0x5bcf9f0
        public event ShopInboxItemEndedHandler Ended;

        // PORTED_RVA: 0x5bcfa8c
        public int Count => _privateCount.GetValue();

        // PORTED_RVA: 0x5bcfaa4
        public double StartTs => _startTs.GetValue();

        // PORTED_RVA: 0x5bcfabc
        public ShopInboxItemDescription Description => _description;

        // PORTED_RVA: 0x5bcfac4
        public ShopInboxItemGroupDescription GroupDescription => _groupDescription;

        public bool IsNew
        {
            // PORTED_RVA: 0x5bcfacc
            get;
            // PORTED_RVA: 0x5bcfad4
            private set;
        }

        public long Uid
        {
            // PORTED_RVA: 0x5bcfadc
            get;
            // PORTED_RVA: 0x5bcfae4
            private set;
        }

        // PORTED_RVA: 0x5bcfaec
        public virtual bool IsSerializable => true;

        // PORTED_RVA: 0x5bc9744
        protected ShopInboxItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
        {
            _groupDescription = groupDescription;
            _description = description;
            _privateCount = new IntPrivate(initNode.GetInt("count", 0));
            _startTs = new DoublePrivate(initNode.GetDouble("start_ts", GameManager.Instance.TsNow.Now));
            Uid = initNode.GetLong("uid", 0L);
            IsNew = initNode.GetBool("is_new", false);
        }

        // PORTED_RVA: 0x5bcae98
        public virtual void Init(IEntity player, long uid)
        {
            Uid = uid;
        }

        // PORTED_RVA: 0x5bca774
        public double GetExpiringTs(IEntity entity)
        {
            int expiredTs = _description.GetExpiredTs(entity, _startTs.GetValue());
            if (expiredTs > 0)
            {
                return expiredTs;
            }
            return _startTs.GetValue() + _groupDescription.ExpiringTime;
        }

        // PORTED_RVA: 0x5bcf02c
        public bool IsExpirable(IEntity entity)
        {
            if (_description.GetExpiredTs(entity, _startTs.GetValue()) > 0)
            {
                return true;
            }
            return _groupDescription.ExpiringTime > 0;
        }

        // PORTED_RVA: 0x5bcafc4
        public virtual bool Check(IEntity player)
        {
            double nowTs = ((Player)player).GetNowTs();
            if (!IsExpirable(player))
            {
                return _privateCount.GetValue() > 0;
            }
            return _privateCount.GetValue() > 0 && nowTs < GetExpiringTs(player);
        }

        public abstract void Take(IEntity player);

        // PORTED_RVA: 0x5bcfaf4
        public virtual void Update(IEntity player)
        {
        }

        // PORTED_RVA: 0x5bcfaf8
        public void SetViewed()
        {
            IsNew = false;
        }

        // PORTED_RVA: 0x5bcfb00
        private void SetNew(bool value)
        {
            IsNew = value;
        }

        // PORTED_RVA: 0x5bcfb08
        public void ChangeAmount(IEntity player, int amount)
        {
            int oldValue = _privateCount.GetValue();
            _privateCount.SetValue(amount);
            if (!Check(player))
            {
                CallEnded();
            }
            IsNew = oldValue < amount;
            CallChanged(oldValue, amount);
        }

        // PORTED_RVA: 0x5bc9a68
        protected void CallChanged(int oldValue, int newValue)
        {
            Changed?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x5bc9a94
        protected void CallEnded()
        {
            Ended?.Invoke(this);
        }

        // PORTED_RVA: 0x5bc9bb8
        protected void SetStartTs(double ts)
        {
            _startTs.SetValue(ts);
        }

        // PORTED_RVA: 0x5bcfbd4
        public virtual void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("id", _description.Id);
            writer.NextValue();
            writer.WriteKeyValue("uid", Uid);
            writer.NextValue();
            writer.WriteKeyValue("count", _privateCount);
            writer.NextValue();
            writer.WriteKeyValue("start_ts", _startTs);
            if (IsNew)
            {
                writer.NextValue();
                writer.WriteKeyValue("is_new", IsNew);
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5bc9bd0
        public virtual void Merge(IShopInboxItem newItem)
        {
            int oldValue = _privateCount.GetValue();
            int newValue = oldValue + newItem.Count;
            _privateCount.SetValue(newValue);
            IsNew = oldValue < newValue;
            Changed?.Invoke(this, oldValue, _privateCount.GetValue());
        }

        // PORTED_RVA: 0x5bd00e8
        public virtual bool CheckMerge(IShopInboxItem newItem)
        {
            if (!_groupDescription.CanMerge)
            {
                return false;
            }
            return _description.StackId == newItem.Description.StackId;
        }

        // PORTED_RVA: 0x5bd01cc
        public virtual IDictionary<string, object> GetCloneInitData()
        {
            return new Dictionary<string, object>();
        }
    }
}
