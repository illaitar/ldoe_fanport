// PORTED_CLASS: Assets.Core.Models.Transport.SurfaceDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Resources.DynamicResource;
using Extensions;

namespace Assets.Core.Models.Transport
{
    public sealed class SurfaceDescription : Description.Description
    {
        private readonly Dictionary<string, ValueTuple<Dictionary<string, DynamicResourceModifier>, IRequirement>> _customModifiersById;
        private readonly ValueTuple<Dictionary<string, DynamicResourceModifier>, IRequirement> _defaultTransportModifiers;

        // PORTED_RVA: 0x5b847d8
        public float TransportDirtPerSecond { get; }

        // PORTED_RVA: 0x5b847e0
        public string MotorcycleFrictionSfx { get; }

        // PORTED_RVA: 0x5b847e8
        public Dictionary<string, TransportMotionSfxDescription> TransportMotionSfxs { get; }

        // PORTED_RVA: 0x5b847f0
        public HashSet<string> Impacts { get; }

        // PORTED_RVA: 0x5b847f8
        public SurfaceDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IRequirement playerApplyRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("player_character_apply_requirement"));
            TransportDirtPerSecond = descrNode.GetFloat("transport_dirt_per_second", 0.09f);
            IRequirement transportApplyRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("transport_apply_requirement"));
            MotorcycleFrictionSfx = descrNode.GetString("motorcycle_friction_sfx", string.Empty);
            Impacts = descrNode.GetHashSet<string>("impacts");
            TransportMotionSfxs = CreateTransportMotionSfxs(descrNode.TryGetNode("transport_motion_sfxs"));
            Dictionary<string, DynamicResourceModifier> playerModifiers = CreateSurfacesModifiers(descrNode.TryGetNode("player_character_modifiers"));
            IDictionary<string, object> customModifiersNode = descrNode.TryGetNode("custom_transport_modifiers");
            Dictionary<string, DynamicResourceModifier> defaultTransportModifiers = CreateSurfacesModifiers(descrNode.TryGetNode("default_transport_modifiers"));
            _defaultTransportModifiers = new ValueTuple<Dictionary<string, DynamicResourceModifier>, IRequirement>(defaultTransportModifiers, transportApplyRequirement);
            _customModifiersById = new Dictionary<string, ValueTuple<Dictionary<string, DynamicResourceModifier>, IRequirement>>(customModifiersNode.Count + 1);
            _customModifiersById.Add("player_avatar_object", new ValueTuple<Dictionary<string, DynamicResourceModifier>, IRequirement>(playerModifiers, playerApplyRequirement));
            foreach (KeyValuePair<string, object> kvp in customModifiersNode)
            {
                _customModifiersById.Add(kvp.Key, new ValueTuple<Dictionary<string, DynamicResourceModifier>, IRequirement>(CreateSurfacesModifiers(kvp.Value.AsNode()), transportApplyRequirement));
            }

            // PORTED_RVA: 0x5b84e7c
            static Dictionary<string, TransportMotionSfxDescription> CreateTransportMotionSfxs(IDictionary<string, object> node)
            {
                Dictionary<string, TransportMotionSfxDescription> result = new Dictionary<string, TransportMotionSfxDescription>(node.Count);
                foreach (string key in node.Keys)
                {
                    result[key] = new TransportMotionSfxDescription(key, node.GetNode(key));
                }
                return result;
            }

            // PORTED_RVA: 0x5b852d4
            static Dictionary<string, DynamicResourceModifier> CreateSurfacesModifiers(IDictionary<string, object> node)
            {
                Dictionary<string, DynamicResourceModifier> result = new Dictionary<string, DynamicResourceModifier>(node.Count);
                foreach (KeyValuePair<string, object> kvp in node)
                {
                    result.Add(kvp.Key, new DynamicResourceModifier(kvp.Value.AsNode()));
                }
                return result;
            }
        }

        // PORTED_RVA: 0x5b856a8
        public Dictionary<string, DynamicResourceModifier> GetSurfaceCustomModifiersById(string id)
        {
            return GetModifiers(id).Item1;
        }

        // PORTED_RVA: 0x5b85708
        public IRequirement GetSurfaceApplyRequirementById(string id)
        {
            return GetModifiers(id).Item2;
        }

        // PORTED_RVA: 0x5b856ac
        private ValueTuple<Dictionary<string, DynamicResourceModifier>, IRequirement> GetModifiers(string id)
        {
            return _customModifiersById.GetValueOrDefault(id, _defaultTransportModifiers);
        }
    }
}
