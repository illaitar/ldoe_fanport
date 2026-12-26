// PORTED_CLASS: Assets.Core.Models.Builder.Collections.BuildingCollection
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Builder.Collections
{
    public sealed class BuildingCollection : IBuildingCollection, IModel, ISerializableObject
    {
        private readonly EntityContext _entityContext;
        private readonly IArguments _rewardArguments;

        // PORTED_RVA: 0x5edacfc
        // PORTED_RVA: 0x5edad98
        public event BuildingCollectionHandler Built;

        // PORTED_RVA: 0x5edae34
        // PORTED_RVA: 0x5edaed0
        public event BuildingCollectionHandler Completed;

        // PORTED_RVA: 0x5edaf6c
        // PORTED_RVA: 0x5edb008
        public event BuildingCollectionHandler TryToCompleteFailed;

        // PORTED_RVA: 0x5edb0a4
        // PORTED_RVA: 0x5edb140
        public event BuildingCollectionHandler Changed;

        // PORTED_RVA: 0x5edb1dc
        // PORTED_RVA: 0x5edb278
        public event BuildingCollectionChangeHandler CollectionItemChanged;

        // PORTED_RVA: 0x5edacf4
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5edb314
        // PORTED_RVA: 0x5edb31c
        public bool IsCompleted { get; private set; }

        // PORTED_RVA: 0x5edb324
        public IBuildingCollectionDescription Description { get; }

        // PORTED_RVA: 0x5edb32c
        public IDictionary<string, IntPrivate> Amounts { get; } = new Dictionary<string, IntPrivate>();

        // PORTED_RVA: 0x5edb334
        public bool IsBuilt
        {
            get
            {
                foreach (KeyValuePair<string, IntPrivate> kvp in Description.Collections)
                {
                    if (Amounts[kvp.Key].GetValue() < kvp.Value.GetValue())
                    {
                        return false;
                    }
                }
                return true;
            }
        }

        // PORTED_RVA: 0x5edb73c
        public BuildingCollection(EntityContext entityContext, IBuildingCollectionDescription description, IDictionary<string, object> initNode)
        {
            _entityContext = entityContext;
            _rewardArguments = _entityContext.Arguments;
            Description = description;
            IDictionary<string, object> collectionsNode = initNode.TryGetNode("collections");
            foreach ((string key, IntPrivate value) in Description.Collections)
            {
                Amounts.Add(key, new IntPrivate(Math.Min(collectionsNode.GetInt(key, 0), value.GetValue())));
            }
            IsCompleted = initNode.GetBool("completed", false);
        }

        // PORTED_RVA: 0x5edbce4
        public bool CheckItemIsBuilt(string itemId)
        {
            if (!Description.Collections.TryGetValue(itemId, out IntPrivate target))
            {
                return false;
            }
            return Amounts[itemId].GetValue() >= target.GetValue();
        }

        // PORTED_RVA: 0x5edbeb8
        public void Fill(IEntity player, IArguments args)
        {
            foreach ((string key, IntPrivate target) in Description.Collections)
            {
                int oldAmount = Amounts[key].GetValue();
                int newAmount = target.GetValue();
                Amounts[key].SetValue(newAmount);
                if (oldAmount != newAmount)
                {
                    CallCollectionItemChanged(key, oldAmount, newAmount);
                }
            }
            MarkChanged();
            CallBuilt();
        }

        // PORTED_RVA: 0x5edc4f0
        public bool CheckCollect(IInventories inventories, IInventoryStack stack)
        {
            if (stack == null)
            {
                return false;
            }
            return Description.Collections.ContainsKey(stack.Id);
        }

        // PORTED_RVA: 0x5edc698
        public void Collect(IInventories inventories, IInventoryStack stack)
        {
            int stackAmount = stack.GetAmount();
            int remainder = Add(stack.Id, stackAmount);
            stack.ChangeAmount(remainder - stackAmount);
            if (remainder == 0)
            {
                inventories.RemoveStack(stack);
            }
            TrySendGasolineUseCollectionAnalytics(stack, remainder - stackAmount);
            OnUpdatedCollection();
            MarkChanged();
        }

        // PORTED_RVA: 0x5edd090
        public void Collect(IInventories inventories, IEnumerable<IInventoryStack> stacks, int count)
        {
            foreach (IInventoryStack stack in stacks)
            {
                int stackAmount = stack.GetAmount();
                int toTake = Math.Min(stackAmount, count);
                int remainder = Add(stack.Id, toTake);
                int diff = remainder - toTake;
                stack.ChangeAmount(diff);
                if (stackAmount + diff == 0)
                {
                    inventories.RemoveStack(stack);
                }
                TrySendGasolineUseCollectionAnalytics(stack, diff);
                count -= toTake;
                if (count == 0)
                {
                    break;
                }
            }
            OnUpdatedCollection();
            MarkChanged();
        }

        // PORTED_RVA: 0x5edcd84
        private void TrySendGasolineUseCollectionAnalytics(IInventoryStack stack, int diff)
        {
            int absDiff = Math.Abs(diff);
            if (diff == 0 || !stack.GetDescription().Tags.Contains("transport_fuel"))
            {
                return;
            }
            AnalyticsManager analyticsManager = _entityContext.AnalyticsManager;
            analyticsManager.CustomTrack(true, true, "gasoline", "collection", Description.Id, absDiff);
        }

        // PORTED_RVA: 0x5edd588
        public void Reset()
        {
            IsCompleted = false;
            foreach (KeyValuePair<string, IntPrivate> kvp in Amounts)
            {
                kvp.Value.SetValue(0);
            }
            OnUpdatedCollection();
            MarkChanged();
        }

        // PORTED_RVA: 0x5edc8d4
        public int Add(string id, int amount)
        {
            if (!Amounts.ContainsKey(id) || !Description.Collections.ContainsKey(id))
            {
                return amount;
            }
            bool wasBuilt = IsBuilt;
            int oldAmount = Amounts[id].GetValue();
            int newAmount = Math.Min(oldAmount + amount, Description.Collections[id].GetValue());
            Amounts[id].SetValue(newAmount);
            UpdateCollectionAnalyticsConfig config = Description.UpdateCollectionAnalyticsConfig;
            if (config.NeedToSend && newAmount - oldAmount > 0)
            {
                _entityContext.AnalyticsManager.CustomTrack(true, true, config.Category, config.Action, config.Label, newAmount - oldAmount, id);
            }
            if (newAmount != oldAmount)
            {
                CallCollectionItemChanged(id, oldAmount, newAmount);
            }
            if (!wasBuilt && IsBuilt)
            {
                CallBuilt();
            }
            return oldAmount + amount - newAmount;
        }

        // PORTED_RVA: 0x5edd858
        public void Set(string id, int amount)
        {
            if (!Description.Collections.TryGetValue(id, out IntPrivate target))
            {
                return;
            }
            int clamped = Math.Min(amount, target.GetValue());
            Amounts[id].SetValue(clamped);
            OnUpdatedCollection();
            MarkChanged();
        }

        // PORTED_RVA: 0x5edda74
        public bool CheckToComplete(IEntity player)
        {
            if (IsCompleted || !IsBuilt)
            {
                return false;
            }
            return Description.Requirement.Check(player);
        }

        // PORTED_RVA: 0x5eddbbc
        public void StartComplete(IEntity player, IArguments args)
        {
            Description.CompleteReward.Award(player, args);
            if (!Description.ImmediateComplete || IsCompleted)
            {
                return;
            }
            Description.AfterCompleteReward.Award(player, args);
            IsCompleted = true;
            CallCompleted();
        }

        // PORTED_RVA: 0x5eddd74
        public void FinishComplete(IEntity player, IArguments args)
        {
            if (IsCompleted)
            {
                return;
            }
            Description.AfterCompleteReward.Award(player, args);
            IsCompleted = true;
            CallCompleted();
        }

        // PORTED_RVA: 0x5eddf00
        public void CompensateResourcesToInbox()
        {
            foreach ((string id, IntPrivate amountPrivate) in Amounts)
            {
                if (!_entityContext.References.ShopInboxItemsDescription.Items.TryGetValue(id, out _))
                {
                    break;
                }
                int amount = amountPrivate.GetValue();
                if (amount > 0)
                {
                    _entityContext.Player.ShopInbox.Add(id, amount, _entityContext.Player);
                }
            }
        }

        // PORTED_RVA: 0x5ede35c
        public void FailedTryToComplete(IEntity player, IArguments args)
        {
            Description.FailedTryToCompleteReward.Award(player, args);
            CallTryToCompleteFailed();
        }

        // PORTED_RVA: 0x5edc4b8
        private void CallBuilt()
        {
            Built?.Invoke(this);
            OnUpdatedCollection();
            MarkChanged();
        }

        // PORTED_RVA: 0x5edded0
        private void CallCompleted()
        {
            Completed?.Invoke(this);
            MarkChanged();
        }

        // PORTED_RVA: 0x5ede4bc
        private void CallTryToCompleteFailed()
        {
            TryToCompleteFailed?.Invoke(this);
        }

        // PORTED_RVA: 0x5edc38c
        private void CallCollectionItemChanged(string stackId, int oldAmount, int newAmount)
        {
            CollectionItemChanged?.Invoke(this, stackId, oldAmount, newAmount);
            OnUpdatedCollection();
            MarkChanged();
        }

        // PORTED_RVA: 0x5edc3d0
        private void MarkChanged()
        {
            CallChanged();
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5edcf50
        private void OnUpdatedCollection()
        {
            Description.UpdateReward.Award(_entityContext.Player, _rewardArguments);
        }

        // PORTED_RVA: 0x5ede4dc
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x5ede4fc
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("completed", IsCompleted);
            writer.NextValue();
            writer.WriteKey("collections");
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (KeyValuePair<string, IntPrivate> kvp in Amounts)
            {
                if (needNext)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(kvp.Key, kvp.Value);
                needNext = true;
            }
            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }
    }
}
