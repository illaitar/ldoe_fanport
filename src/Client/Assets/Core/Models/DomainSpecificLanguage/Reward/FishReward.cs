// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FishReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.FishingFacilities;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class FishReward : Reward
    {
        private readonly string _fishingFacilityId;

        // PORTED_RVA: 0x46f0bb8
        public FishReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _fishingFacilityId = descrNode.GetString("fishing_facility_id", string.Empty);
        }

        // PORTED_RVA: 0x46f0c48
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            FishingFacilityDescription description = entity.Context.References.FishingFacilities[_fishingFacilityId];
            Player player = (Player)entity;
            IInventories targetInventory = GetTargetInventory(arguments);
            if (targetInventory == null)
            {
                return new EmptyRewardResult(Type);
            }
            IRandomModel randomModel = player.RandomModels[description.RandomId];
            double volume = description.Volume.Generate(entity, arguments);
            Dictionary<string, int> caughtFishes = new Dictionary<string, int>();
            Dictionary<string, (int, int)> pool = new Dictionary<string, (int, int)>();
            int totalWeight = 0;
            foreach (KeyValuePair<string, FishDescription> pair in description.Fishes)
            {
                FishDescription fish = pair.Value;
                if (fish.Requirement.Check(entity, arguments))
                {
                    int weight = (int)fish.Weight.Generate(entity, null);
                    if (weight > 0)
                    {
                        int maxCount = (int)fish.MaxCount.Generate(entity, null);
                        if (maxCount > 0)
                        {
                            pool[pair.Key] = (weight, maxCount);
                            totalWeight += weight;
                        }
                    }
                }
            }
            for (int currentVolume = 0; (double)currentVolume < volume;)
            {
                int rand = randomModel.FromRange(0, totalWeight);
                string chosenFishId = string.Empty;
                int acc = 0;
                foreach (KeyValuePair<string, (int, int)> pair in pool)
                {
                    acc += pair.Value.Item1;
                    chosenFishId = pair.Key;
                    if (acc >= rand)
                    {
                        break;
                    }
                }
                if (!caughtFishes.TryGetValue(chosenFishId, out int count))
                {
                    caughtFishes[chosenFishId] = 0;
                }
                count++;
                caughtFishes[chosenFishId] = count;
                (int weight, int maxCount) poolItem = pool[chosenFishId];
                if (poolItem.maxCount <= count)
                {
                    totalWeight -= poolItem.weight;
                    pool.Remove(chosenFishId);
                }
                if (pool.Count == 0)
                {
                    break;
                }
                currentVolume += description.Fishes[chosenFishId].Volume;
            }
            foreach (KeyValuePair<string, int> pair in caughtFishes)
            {
                if (pair.Value != 0)
                {
                    FishInventoryStackDescription stackDescription = (FishInventoryStackDescription)References.Instance.InventoryStacks[pair.Key];
                    IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, pair.Key, stackDescription, EmptyRaw.Default);
                    stack.ChangeAmount(pair.Value);
                    stack.SetAdditionalData(new Dictionary<string, object>
                    {
                        { "fishing_facility_id", _fishingFacilityId }
                    });
                    targetInventory.Add(stack);
                }
            }
            return new EmptyRewardResult(Type);

            // PORTED_RVA: 0x46f1b90
            static IInventories GetTargetInventory(IArguments targetArguments)
            {
                if (targetArguments == null)
                {
                    return null;
                }
                if (targetArguments.GetObject("inventories") is IInventories inventories)
                {
                    return inventories;
                }
                if (targetArguments.GetObject("location_object") is ILocationObject locationObject
                    && targetArguments.GetObject("location") is LocationModel location)
                {
                    return locationObject.GetInventory(location);
                }
                return null;
            }
        }
    }
}
