// PORTED_CLASS: Assets.Core.Models.DecorObjects.DecorObjectModel
using System;
using Assets.Core.Models.DecorObjects.Views;
using UnityEngine;

namespace Assets.Core.Models.DecorObjects
{
    public sealed class DecorObjectModel
    {
        public LocationDecorObjectView Description { get; }
        public (Vector3, float)? Data { get; }

        // PORTED_RVA: 0x5e219c0
        public DecorObjectModel(LocationDecorObjectView description, (Vector3, float)? data)
        {
            Description = description;
            Data = data;
        }

        // PORTED_RVA: 0x5e21a08
        public Vector4 DataToPosition()
        {
            if (!Data.HasValue)
            {
                return Vector4.zero;
            }
            return new Vector4(Data.Value.Item1.x, Data.Value.Item2, Data.Value.Item1.z, Data.Value.Item1.y);
        }
    }
}
