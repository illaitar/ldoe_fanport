// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorDamage
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Location;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Resources;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationControllerGeneratorDamage
    {
        // PORTED_RVA: 0x4b4b0ac
        public LocationControllerGeneratorDamage(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            DamageLocation(locationController, out locationController.ResourcesDamage, out IDictionary<CharacterModel, double> charactersResult);
            foreach (KeyValuePair<CharacterModel, double> pair in charactersResult)
            {
                LimitedResource health = pair.Key.Stats.Get<LimitedResource>("health");
                health.SetAmount(health.GetAmount() - pair.Value);
            }
        }

        // PORTED_RVA: 0x4b4e024
        private void DamageLocation(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController, out global::System.Collections.Generic.HashSet<global::Assets.Core.Models.ResourceObjects.ResourceObjectModel> resourcesResult, out global::System.Collections.Generic.IDictionary<global::Assets.Core.Models.Characters.CharacterModel, double> charactersResult)
        {
            resourcesResult = new HashSet<ResourceObjectModel>();
            charactersResult = new Dictionary<CharacterModel, double>();
            List<CharacterModel> characters = locationController.LocationModel.Characters.ToList();
            foreach (CharacterModel character in characters)
            {
                LimitedResource health = character.Stats.Get<LimitedResource>("health");
                if (Math.Abs(health.GetAmount() - health.Maximum) > 0.001)
                {
                    return;
                }
            }
            IReadOnlyList<DamageLocationRule> rules = locationController.LocationModel.Description.DamageLocation;
            if (rules == null || rules.Count == 0)
            {
                return;
            }
            double totalWeight = 0.0;
            foreach (DamageLocationRule rule in rules)
            {
                totalWeight += rule.Weight;
            }
            Random random = new Random();
            double targetWeight = totalWeight * random.NextDouble();
            double accumulatedWeight = 0.0;
            DamageLocationRule selectedRule = null;
            for (int i = 0; i < rules.Count; i++)
            {
                DamageLocationRule rule = rules[i];
                accumulatedWeight += rule.Weight;
                if (accumulatedWeight >= targetWeight)
                {
                    selectedRule = rule;
                    break;
                }
            }
            if (selectedRule == null)
            {
                return;
            }
            for (int i = 0; i < selectedRule.Characters.Length; i++)
            {
                DamageLocationCharacterRule characterRule = selectedRule.Characters[i];
                List<CharacterModel> matchingCharacters = new List<CharacterModel>();
                foreach (CharacterModel character in characters)
                {
                    if (character.Id == characterRule.CharacterId)
                    {
                        matchingCharacters.Add(character);
                    }
                }
                int count = (int)(random.NextDouble() * (characterRule.MaxCount - characterRule.MinCount) + characterRule.MinCount);
                while (count > 0 && matchingCharacters.Count > 0)
                {
                    int index = (int)(random.NextDouble() * matchingCharacters.Count);
                    CharacterModel target = matchingCharacters[index];
                    double damage = random.NextDouble() * (characterRule.MaxDamage - characterRule.MinDamage) + characterRule.MinDamage;
                    charactersResult.Add(target, damage);
                    matchingCharacters.RemoveAt(index);
                    count--;
                }
            }
            List<ResourceObjectModel> resources = locationController.LocationModel.ResourceObjects.ToList();
            for (int i = 0; i < selectedRule.Resources.Length; i++)
            {
                DamageLocationResourceRule resourceRule = selectedRule.Resources[i];
                List<ResourceObjectModel> matchingResources = new List<ResourceObjectModel>();
                foreach (ResourceObjectModel resource in resources)
                {
                    if (resource.Id == resourceRule.ResourceId)
                    {
                        matchingResources.Add(resource);
                    }
                }
                int count = (int)(random.NextDouble() * (resourceRule.MaxCount - resourceRule.MinCount) + resourceRule.MinCount);
                while (count > 0 && matchingResources.Count > 0)
                {
                    int index = (int)(random.NextDouble() * matchingResources.Count);
                    resourcesResult.Add(matchingResources[index]);
                    matchingResources.RemoveAt(index);
                    count--;
                }
            }
        }
    }
}
