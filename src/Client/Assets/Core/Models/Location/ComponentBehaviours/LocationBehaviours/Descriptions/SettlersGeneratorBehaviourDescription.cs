// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.SettlersGeneratorBehaviourDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public class SettlersGeneratorBehaviourDescription : LocationBehaviourDescriptionBase
    {
        private readonly struct SettlerGenerationRule
        {
            public readonly float Weight;
            public readonly string Name;
            public readonly string Spec;
            public readonly bool Injured;
            public readonly HashSet<string> Perks;

            // PORTED_RVA: 0x5d483b0
            public SettlerGenerationRule(float weight, string name, string spec, bool injured, HashSet<string> perks)
            {
                Weight = weight;
                Name = name;
                Spec = spec;
                Injured = injured;
                Perks = perks;
            }
        }

        private readonly string _incomingSettlersComponentId;
        private readonly string _randomId;
        private readonly SettlerGenerationRule[] _generationRules;
        private readonly Random _random = new Random();
        private readonly float _updatePeriod;
        private readonly string _updateRequirement;

        // PORTED_RVA: 0x5d4767c
        public SettlersGeneratorBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _incomingSettlersComponentId = descrNode.GetString("cid_incoming_settlers", string.Empty);
            _generationRules = BuildGenerationRules(descrNode.GetNodeList("generation_rules"));
            _randomId = descrNode.GetString("random", string.Empty);
            _updatePeriod = descrNode.GetFloat("update_period", 0f);
            _updateRequirement = descrNode.GetString("update_requirement", string.Empty);
        }

        // PORTED_RVA: 0x5d47c38
        public override IEnumerable<string> GetComponentIds()
        {
            yield return _incomingSettlersComponentId;
        }

        // PORTED_RVA: 0x5d47cec
        public override IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid)
        {
            yield break;
        }

        // PORTED_RVA: 0x5d47d38
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield break;
        }

        // PORTED_RVA: 0x5d47dd8
        public SettlersLocationComponent GetIncomingSettlersComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<SettlersLocationComponent>(_incomingSettlersComponentId);
        }

        // PORTED_RVA: 0x5d47e30
        public bool CheckToUpdate(LocationModel location, double lastTs)
        {
            double now = location.Context.TsNow.Now;
            var requirement = location.Context.References.Requirements[_updateRequirement].Requirement;
            if (now - lastTs < _updatePeriod)
            {
                return false;
            }
            return requirement.Check(location.Context.Player);
        }

        // PORTED_RVA: 0x5d48048
        public void GenerateNewSettlerData(LocationModel location, SettlersLocationComponent incomingSettlersComponent)
        {
            SettlerGenerationRule rule = GetCurrentRule(location);
            SettlerData settlerData = new SettlerData
            {
                Name = rule.Name,
                Spec = rule.Spec,
                Injured = rule.Injured,
                Perks = rule.Perks
            };
            incomingSettlersComponent.AddSettler(settlerData);
        }

        // PORTED_RVA: 0x5d480e4
        private SettlerGenerationRule GetCurrentRule(LocationModel location)
        {
            if (_generationRules.Length == 0)
            {
                return new SettlerGenerationRule(0f, string.Empty, string.Empty, false, new HashSet<string>());
            }

            float totalWeight = 0f;
            for (int i = 0; i < _generationRules.Length; i++)
            {
                totalWeight += _generationRules[i].Weight;
            }

            double roll = !string.IsNullOrEmpty(_randomId)
                ? location.Context.Player.Get<RandomModels>("randoms")[_randomId].FromRange(0f, 1f, true)
                : _random.NextDouble();

            SettlerGenerationRule selected = _generationRules[0];
            double cumulative = 0.0;
            for (int i = 0; i < _generationRules.Length; i++)
            {
                cumulative += _generationRules[i].Weight;
                double threshold = totalWeight <= 0f ? 1.0 : cumulative / totalWeight;
                if (roll <= threshold)
                {
                    selected = _generationRules[i];
                    break;
                }
            }
            return selected;
        }

        // PORTED_RVA: 0x5d47838
        private static SettlerGenerationRule[] BuildGenerationRules(IList<IDictionary<string, object>> rawRules)
        {
            if (rawRules.Count == 0)
            {
                return Array.Empty<SettlerGenerationRule>();
            }

            SettlerGenerationRule[] result = new SettlerGenerationRule[rawRules.Count];
            for (int i = 0; i < rawRules.Count; i++)
            {
                IDictionary<string, object> raw = rawRules[i];
                float weight = raw.GetFloat("weight", 0f);
                string name = raw.GetString("name", string.Empty);
                string spec = raw.GetString("spec", string.Empty);
                bool injured = raw.GetBool("injured", false);
                HashSet<string> perks = raw.GetHashSetString("perks");
                result[i] = new SettlerGenerationRule(weight, name, spec, injured, perks);
            }
            return result;
        }
    }
}
