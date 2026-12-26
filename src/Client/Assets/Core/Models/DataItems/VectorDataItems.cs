// PORTED_CLASS: Assets.Core.Models.DataItems.VectorDataItems
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DataItems
{
    public class VectorDataItems : DataItemsBase<Vector3>
    {
        // PORTED_RVA: 0x5e23d38
        public VectorDataItems(IDictionary<string, object> node)
        {
            foreach (string key in node.Keys)
            {
                Add(key, node.GetVector3(key, default(Vector3)));
            }
        }

        // PORTED_RVA: 0x5e240b4
        protected override void SerializeItem(ISerializeWriter writer, string key, DataItem<Vector3> value)
        {
            writer.WriteKeyValue(key, value.GetValue());
        }
    }
}
