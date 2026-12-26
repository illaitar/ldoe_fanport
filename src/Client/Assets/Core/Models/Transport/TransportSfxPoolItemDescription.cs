// PORTED_CLASS: Assets.Core.Models.Transport.TransportSfxPoolItemDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Transport
{
    public sealed class TransportSfxPoolItemDescription : Description.Description
    {
        // PORTED_RVA: 0x5b91250
        public string Addressable { get; }

        // PORTED_RVA: 0x5b91258
        public Vector3 Position { get; }

        // PORTED_RVA: 0x5b91264
        public Vector3 Rotation { get; }

        // PORTED_RVA: 0x5b91270
        public float? OverridenEmitAdditiveFactor { get; }

        // PORTED_RVA: 0x5b91278
        public float? OverridenEmitMultiplicativeFactor { get; }

        // PORTED_RVA: 0x5b90b74
        public TransportSfxPoolItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Addressable = descrNode.GetString("addressable", string.Empty);
            Position = descrNode.GetVector3("position");
            Rotation = descrNode.GetVector3("rotation");
            OverridenEmitAdditiveFactor = descrNode.ContainsKey("overriden_emit_additive_factor")
                ? descrNode.GetFloat("overriden_emit_additive_factor", 0f)
                : (float?)null;
            OverridenEmitMultiplicativeFactor = descrNode.ContainsKey("overriden_emit_multiplicative_factor")
                ? descrNode.GetFloat("overriden_emit_multiplicative_factor", 0f)
                : (float?)null;
        }
    }
}
