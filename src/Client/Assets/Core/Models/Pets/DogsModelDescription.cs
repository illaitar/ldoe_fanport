// PORTED_CLASS: Assets.Core.Models.Pets.DogsModelDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Pets
{
    public class DogsModelDescription : global::Assets.Core.Models.Description.Description
    {
        public readonly DogSpawnDescription DogDefault;
        public readonly DogSpawnDescription DogOutdoorDescription;
        public readonly DogSpawnDescription DogOutdoorAtHomeDescription;
        public readonly DogSpawnDescription[] DogsAtHomeDescriptions = new DogSpawnDescription[3];

        // PORTED_RVA: 0x5cb37c4
        public DogsModelDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            DogDefault = new DogSpawnDescription(descrNode.GetNode("dog_default"));
            DogOutdoorDescription = new DogSpawnDescription(descrNode.GetNode("dog_outdoor"));
            DogOutdoorAtHomeDescription = new DogSpawnDescription(descrNode.GetNode("dog_outdoor_at_home"));
            IList<IDictionary<string, object>> list = descrNode.GetNodeList("dogs_at_home");
            for (int i = 0; i < list.Count && i < DogsAtHomeDescriptions.Length; i++)
            {
                DogsAtHomeDescriptions[i] = new DogSpawnDescription(list[i]);
            }
        }

        // PORTED_RVA: 0x5cb19f0
        public DogSpawnDescription GetDogOutdoorDescription(string locationId)
        {
            return locationId == "home" ? DogOutdoorAtHomeDescription : DogOutdoorDescription;
        }

        // PORTED_RVA: 0x5cb2570
        public static bool IsTrueFriend(IPetInventoryStack stack)
        {
            return stack.Perks.Contains("dog_outdoor_perk");
        }

        // PORTED_RVA: 0x5cb1954
        public static bool CanSpawnDogOutdoor(LocationModel locationModel, PetInventoryStack stack)
        {
            return locationModel.Description.CanSpawnDogOutdoor && stack.Perks.Contains("dog_outdoor_perk");
        }

        // PORTED_RVA: 0x5cb1a60
        public static string GetDogOutdoorBehaviour(string locationId, PetInventoryStack stack)
        {
            if (locationId == "home")
            {
                return stack.Perks.Contains("horde_attack_perk")
                    ? "dog_at_home_with_detect_outdoor_perk"
                    : "dog_at_home_outdoor_perk";
            }
            return "dog_outdoor_behaviour";
        }

        // PORTED_RVA: 0x5cb1488
        public static string GetDogWalkAroundBehaviour(PetInventoryStack stack)
        {
            return stack.Perks.Contains("horde_attack_perk")
                ? "dog_at_home_with_detect"
                : "dog_at_home";
        }
    }
}
