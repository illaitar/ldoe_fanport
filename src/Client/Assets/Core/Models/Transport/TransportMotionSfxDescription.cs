// PORTED_CLASS: Assets.Core.Models.Transport.TransportMotionSfxDescription
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Transport
{
    public sealed class TransportMotionSfxDescription : Description.Description
    {
        // PORTED_RVA: 0x5b8fc2c
        public float EmitAdditiveFactor { get; }

        // PORTED_RVA: 0x5b8fc34
        public float EmitMultiplicativeFactor { get; }

        // PORTED_RVA: 0x5b8fc3c
        public TransportSfxGroupDescription StaticSfxGroup { get; }

        // PORTED_RVA: 0x5b8fc44
        public Dictionary<string, TransportSfxGroupDescription> SfxGroupsByMotionTypes { get; }

        // PORTED_RVA: 0x5b8fc4c
        public Dictionary<string, TransportSfxPoolItemDescription> SfxPool { get; }

        // PORTED_RVA: 0x5b8fc54
        public TransportMotionSfxDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            EmitAdditiveFactor = descrNode.GetFloat("emit_additive_factor", 0f);
            EmitMultiplicativeFactor = descrNode.GetFloat("emit_multiplicative_factor", 0f);
            StaticSfxGroup = new TransportSfxGroupDescription("static_sfx_group", descrNode.TryGetNode("static_sfx_group"));
            SfxGroupsByMotionTypes = CreateMotionTypes(descrNode.GetNode("sfx_groups_by_motion_type"));
            SfxPool = CreateSfxPool(descrNode.GetNode("sfx_pool"));

            // PORTED_RVA: 0x5b8fea8
            static Dictionary<string, TransportSfxGroupDescription> CreateMotionTypes(IDictionary<string, object> node)
            {
                Dictionary<string, TransportSfxGroupDescription> result = new Dictionary<string, TransportSfxGroupDescription>(node.Count);
                foreach (string key in node.Keys)
                {
                    result[key] = new TransportSfxGroupDescription(key, node.GetNode(key));
                }
                return result;
            }

            // PORTED_RVA: 0x5b902fc
            static Dictionary<string, TransportSfxPoolItemDescription> CreateSfxPool(IDictionary<string, object> node)
            {
                Dictionary<string, TransportSfxPoolItemDescription> result = new Dictionary<string, TransportSfxPoolItemDescription>(node.Count);
                foreach (string key in node.Keys)
                {
                    result[key] = new TransportSfxPoolItemDescription(key, node.GetNode(key));
                }
                return result;
            }
        }

        // PORTED_RVA: 0x5b90750
        public void FillSfxIdsByMotionType(HashSet<string> sfxIds, string paintPattern, bool? forward, bool? turnLeft)
        {
            ValueTuple<string, bool>? info = GetMotionTypeInfo(forward, turnLeft);
            if (!info.HasValue)
            {
                return;
            }

            (string motionTypeId, bool isSingle) = info.Value;
            if (!TryFillSfxIds(sfxIds, motionTypeId, paintPattern) && !isSingle)
            {
                string forwardMotionTypeId = GetMotionTypeInfo(forward, null).Value.Item1;
                string turnMotionTypeId = GetMotionTypeInfo(null, turnLeft).Value.Item1;
                TryFillSfxIds(sfxIds, forwardMotionTypeId, paintPattern);
                TryFillSfxIds(sfxIds, turnMotionTypeId, paintPattern);
            }
        }

        // PORTED_RVA: 0x5b90a70
        private bool TryFillSfxIds(HashSet<string> sfxIds, string motionTypeId, string paintPattern)
        {
            if (!SfxGroupsByMotionTypes.TryGetValue(motionTypeId, out TransportSfxGroupDescription group))
            {
                return false;
            }

            HashSet<string> groupSfxIds;
            if (string.IsNullOrEmpty(paintPattern) || !group.OverrideByPaintPattern.TryGetValue(paintPattern, out groupSfxIds))
            {
                groupSfxIds = group.Default;
            }

            sfxIds.AddRange(groupSfxIds);
            return true;
        }

        // PORTED_RVA: 0x5b90890
        private static ValueTuple<string, bool>? GetMotionTypeInfo(bool? forward, bool? turnLeft)
        {
            if (!forward.HasValue)
            {
                if (!turnLeft.HasValue)
                {
                    return null;
                }

                return new ValueTuple<string, bool>(turnLeft.Value ? "turn_left" : "turn_right", true);
            }

            if (forward.Value)
            {
                if (!turnLeft.HasValue)
                {
                    return new ValueTuple<string, bool>("forward", true);
                }

                return new ValueTuple<string, bool>(turnLeft.Value ? "forward.turn_left" : "forward.turn_right", false);
            }

            if (!turnLeft.HasValue)
            {
                return new ValueTuple<string, bool>("backward", true);
            }

            return new ValueTuple<string, bool>(turnLeft.Value ? "backward.turn_left" : "backward.turn_right", false);
        }
    }
}
