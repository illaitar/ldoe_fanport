// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.InventoryStack`1
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack.Behaviours;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public abstract class InventoryStack<T> : IInventoryStack, IIdentified, ITyped, ISerializableObject
        where T : InventoryStackDescription
    {
        protected readonly IClientReferences _references;
        private static IStackAwareSortOrder _defaultSortOrder = new DefaultSortOrder();

        // PORTED_RVA: 0x6df299c, 0x6df2a38
        public event InventoryStackChangedHandler Changed;

        // PORTED_RVA: 0x6df2ad4, 0x6df2b70
        public event InventoryStackAmountChangedHandler AmountChanged;

        // PORTED_RVA: 0x6df2c0c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x6df2c14
        public string Id { get; }

        // PORTED_RVA: 0x6df2c1c
        public string Type => Description.Type;

        // PORTED_RVA: 0x6df2c34
        public T Description { get; }

        // PORTED_RVA: 0x6df2c3c, 0x6df2c44
        public ResourceCollection BehavioursData { get; private set; }

        // PORTED_RVA: 0x6df2c4c
        public bool HasBehaviours { get; }

        // PORTED_RVA: 0x6df2c54, 0x6df2c5c
        public bool BehavioursInited { get; private set; }

        // PORTED_RVA: 0x6df2c64, 0x6df2c6c
        public IDictionary<string, object> AdditionalData { get; private set; }

        // PORTED_RVA: 0x6df2c74
        private static IStackAwareSortOrder DefaultSortOrder => _defaultSortOrder ?? (_defaultSortOrder = new DefaultSortOrder());

        // PORTED_RVA: 0x6df2de0
        protected InventoryStack(string id, T description, IDictionary<string, object> initNode)
            : this(id, description, initNode, References.Instance)
        {
        }

        // PORTED_RVA: 0x6df2e68
        protected InventoryStack(string id, T description, IDictionary<string, object> initNode, IClientReferences references)
        {
            _references = references;
            Id = id;
            Description = description;
            HasBehaviours = Description.Behaviours.Count > 0;
            CreateBehavioursData(initNode);
            AdditionalData = initNode.TryGetNode("additional_data");
        }

        // PORTED_RVA: 0x6df2f7c
        public void SetAdditionalData(IDictionary<string, object> additionalData)
        {
            AdditionalData = new Dictionary<string, object>(additionalData);
        }

        // PORTED_RVA: 0x6df3000
        public void OverwriteBehavioursData(ResourceCollection behavioursData)
        {
            BehavioursData = new ResourceCollection(behavioursData);
        }

        // PORTED_RVA: 0x6df3070
        public virtual int GetStackAwareSortOrder()
        {
            return DefaultSortOrder.GetSortOrder();
        }

        // PORTED_RVA: 0x6df3148, 0x69c1d50, 0x69c1d58
        private void CreateBehavioursData(IDictionary<string, object> initNode)
        {
            IDictionary<string, object> behavioursResources = initNode.TryGetNode("behaviours_resources");
            BehavioursData = new ResourceCollection(GetResourceDescriptions().Select(resourceDescription => resourceDescription.Value.BuildResource(null, behavioursResources)));
        }

        // PORTED_RVA: 0x6df32a8
        private Descriptions<IResourceDescription> GetResourceDescriptions()
        {
            Descriptions<IResourceDescription> descriptions = new Descriptions<IResourceDescription>();
            foreach (IInventoryStackBehaviourDescription behaviour in Description.Behaviours.Values)
            {
                foreach (KeyValuePair<string, IResourceDescription> resource in behaviour.Resources)
                {
                    if (!descriptions.ContainsKey(resource.Key))
                    {
                        descriptions.Add(resource.Key, resource.Value);
                    }
                }
            }
            return descriptions;
        }

        // PORTED_RVA: 0x6df365c
        public void InitBehaviours(EntityContext context, IEntity owner)
        {
            if (!HasBehaviours || BehavioursInited)
            {
                return;
            }
            BehavioursInited = true;
            foreach (IInventoryStackBehaviourDescription behaviour in Description.Behaviours.Values)
            {
                behaviour.Init(context, owner, this);
            }
        }

        // PORTED_RVA: 0x6df3860
        public void UpdateBehaviours(EntityContext context, IInventoryCell inventoryCell, double deltaTime)
        {
            if (!HasBehaviours)
            {
                return;
            }
            foreach (IInventoryStackBehaviourDescription behaviour in Description.Behaviours.Values)
            {
                behaviour.Update(context, inventoryCell, this, deltaTime);
            }
        }

        // PORTED_RVA: 0x6df3a5c
        public void DisposeBehaviours(IEntity entity)
        {
            if (!HasBehaviours || !BehavioursInited)
            {
                return;
            }
            BehavioursInited = false;
            foreach (IInventoryStackBehaviourDescription behaviour in Description.Behaviours.Values)
            {
                behaviour.Dispose(entity, this);
            }
        }

        // PORTED_RVA: 0x6df3c4c
        public InventoryStackDescription GetDescription()
        {
            return Description;
        }

        // PORTED_RVA: 0x6df3c54
        public float GetCost()
        {
            return (float)Description.Cost.GetAmount(this);
        }

        public abstract bool IsEmpty();
        public abstract bool CheckMerge(IInventoryStack stack);

        // PORTED_RVA: 0x6df3d0c
        public IInventoryStack Clone()
        {
            IInventoryStack clone = CreateStack(GetCloneRawNode());
            clone.OverwriteBehavioursData(BehavioursData);
            clone.SetAdditionalData(AdditionalData);
            return clone;
        }

        // PORTED_RVA: 0x6df3e58
        protected virtual IInventoryStack CreateStack(IDictionary<string, object> rawData)
        {
            return FactoryManager.Instance.Build<IInventoryStack>(Description.Type, Description.Id, Description, rawData);
        }

        protected abstract IDictionary<string, object> GetCloneRawNode();
        public abstract int SetAmount(int amount);
        public abstract int GetAmount();
        public abstract int DefaultMaxAmount();
        public abstract int ChangeAmount(int diff);

        // PORTED_RVA: 0x6df3fe4
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool nextValue = false;
            if (BehavioursData.Count > 0)
            {
                writer.WriteKeyValue("behaviours_resources", BehavioursData);
                nextValue = true;
            }
            if (AdditionalData.Count > 0)
            {
                if (BehavioursData.Count > 0)
                {
                    writer.NextValue();
                }
                SerializationUtils.WriteCustomKeyValue(writer, "additional_data", AdditionalData);
                nextValue = true;
            }
            OnSerialize(writer, nextValue);
            writer.WriteDictionaryEnd();
        }

        protected abstract void OnSerialize(ISerializeWriter writer, bool nextValue);

        // PORTED_RVA: 0x6df42c0
        public void MarkAsMoved()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x6df42e0
        protected void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x6df4300
        protected void CallAmountChanged(int oldAmount, int newAmount)
        {
            AmountChanged?.Invoke(this, oldAmount, newAmount);
            Changed?.Invoke(this);
        }
    }
}
