// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.ImprovableFurnitureInventoryStack
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class ImprovableFurnitureInventoryStack : SingleInventoryStack
    {
        private readonly IntPrivate _level;

        public int Level
        {
            // PORTED_RVA: 0x5d7dc18
            get => _level.GetValue();
            // PORTED_RVA: 0x5d7dc30
            set => _level.SetValue(value);
        }

        // PORTED_RVA: 0x5d7d784
        public ImprovableFurnitureInventoryStack(string id, InventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
            _level = new IntPrivate(initNode.GetInt("level", 0));
        }

        // PORTED_RVA: 0x5d7d8dc
        protected override IDictionary<string, object> GetCloneRawNode()
        {
            if (BehavioursData.Count < 1)
            {
                return EmptyRaw.Default;
            }
            return new Dictionary<string, object>();
        }

        // PORTED_RVA: 0x5d7d9d4
        protected override IInventoryStack CreateStack(IDictionary<string, object> rawData)
        {
            ImprovableFurnitureInventoryStack stack = (ImprovableFurnitureInventoryStack)FactoryManager.Instance.Build<IInventoryStack>(Type, Description.Id, Description, rawData);
            stack._level.SetValue(_level.GetValue());
            return stack;
        }

        // PORTED_RVA: 0x5d7dc48
        protected override void OnSerialize(ISerializeWriter writer, bool nextValue)
        {
            if (nextValue)
            {
                writer.NextValue();
            }
            writer.WriteKeyValue("level", _level);
        }
    }
}
