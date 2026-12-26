// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.UidComponent
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class UidComponent : ISerializableObject
    {
        private static int _next;

        public static int Next
        {
            // PORTED_RVA: 0x5da2ae8
            get => _next;
            // PORTED_RVA: 0x5da2b30
            set => _next = value;
        }

        // PORTED_RVA: 0x5da2b7c
        public int Value { get; }

        // PORTED_RVA: 0x5da2b84
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5da2b8c
        public UidComponent(IDictionary<string, object> initNode)
        {
            Value = initNode.ContainsKey("uid") ? initNode.GetInt("uid", 0) : _next++;
        }

        // PORTED_RVA: 0x5da2cac
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteKeyValue("uid", Value);
        }

        // PORTED_RVA: 0x5da2d74
        private static void ResetStatics()
        {
            _next = 0;
        }
    }
}
