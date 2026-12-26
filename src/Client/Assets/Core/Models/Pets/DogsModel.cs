// PORTED_CLASS: Assets.Core.Models.Pets.DogsModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Helpers;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Common.ReactCore;
using Extensions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace Assets.Core.Models.Pets
{
    public class DogsModel : IModel, ISerializableObject
    {
        private readonly EntityContext _context;
        private readonly DogsModelDescription _description;
        private IController _dogEnergyCalculator = BaseEmptyController.Instance;

        // PORTED_RVA: 0x5cafa40
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5cafa48
        public IDictionary<string, DogCharacterInfo> DogCharacterInfos { get; } = new Dictionary<string, DogCharacterInfo>();

        // PORTED_RVA: 0x5cafa50
        public DogsModel(EntityContext context, IDictionary<string, object> initNode)
        {
            _context = context;
            _description = _context.References.DogsModelDescription;
            if (initNode != null)
            {
                foreach (string key in initNode.Keys)
                {
                    IDictionary<string, object> node = initNode.GetNode(key);
                    string avatarId = node.GetString("avatar_id", "");
                    CharacterModel characterModel = new CharacterModel(
                        avatarId,
                        context.References.Avatars[avatarId],
                        context,
                        node.TryGetNode("character"),
                        true);
                    DogCharacterInfo info = new DogCharacterInfo(avatarId, characterModel);
                    info.CharacterModel.SetSerializable(false);
                    info.CharacterModel.RestoreDynamicStats();
                    DogCharacterInfos.Add(key, info);
                }
            }

            IInventories petsWalkAround = _context.Player.PlayerInventories.Get("pets_walk_around");
            petsWalkAround.StackAdded += OnPetsWalkAdded;
            petsWalkAround.StackRemoved += OnPetsWalkRemoved;

            IInventories petsWithYou = _context.Player.PlayerInventories.Get("pets_with_you");
            petsWithYou.StackAdded += OnPetsWithYouAdded;
            petsWithYou.StackRemoved += OnPetsWithYouRemoved;
        }

        // PORTED_RVA: 0x5cb038c
        public bool TryGetPlayerDogOutdoorStack(out PetInventoryStack stack)
        {
            stack = null;
            IInventoryCell cell = _context.Player.PlayerInventories.Get("pets_with_you").Cells.First();
            if (!cell.IsEmpty())
            {
                stack = (PetInventoryStack)cell.Stack;
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x5cb061c
        public bool IsDogWithPlayer(int uid)
        {
            return TryGetPlayerDogOutdoorStack(out PetInventoryStack stack) && stack.Uid == uid;
        }

        // PORTED_RVA: 0x5cb06a0
        public bool HasDogInventory(string uid)
        {
            if (DogCharacterInfos.TryGetValue(uid, out DogCharacterInfo info))
            {
                return !info.CharacterModel.Equip.IsEmpty();
            }
            return false;
        }

        // PORTED_RVA: 0x5cb07fc
        public void TryRemovePlayerDog(IPetInventoryStack petStack)
        {
            DogCharacterInfos.Remove(petStack.Uid.ToString());
        }

        // PORTED_RVA: 0x5cb0940
        public void TrySpawnPlayerDogs(LocationModel locationModel)
        {
            if (locationModel.Id == "home")
            {
                foreach (IInventoryCell cell in _context.Player.PlayerInventories.Get("pets_walk_around").Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        PetInventoryStack stack = (PetInventoryStack)cell.Stack;
                        DogSpawnDescription spawnDescription = _description.DogsAtHomeDescriptions[cell.CellIndex];
                        TryDespawnDog(locationModel, spawnDescription.AvatarId);
                        int breedNumber = _context.References.DogBreeds.GetBreed(stack.Description.Breed).BreedNumber;
                        Vector3 position = spawnDescription.Position.Generate(_context.Player, locationModel);
                        SpawnDog(
                            locationModel,
                            stack,
                            spawnDescription.AvatarId,
                            breedNumber,
                            position,
                            spawnDescription.Rotation,
                            DogsModelDescription.GetDogWalkAroundBehaviour(stack));
                    }
                }
            }

            if (TryGetPlayerDogOutdoorStack(out PetInventoryStack outdoorStack)
                && (locationModel.Id == "home" || DogsModelDescription.CanSpawnDogOutdoor(locationModel, outdoorStack)))
            {
                DogSpawnDescription outdoorDescription = _description.GetDogOutdoorDescription(locationModel.Id);
                TryDespawnDog(locationModel, outdoorDescription.AvatarId);
                int breedNumber = _context.References.DogBreeds.GetBreed(outdoorStack.Description.Breed).BreedNumber;
                Vector3 position = outdoorDescription.Position.Generate(_context.Player, locationModel);
                CharacterModel dogCharacter = SpawnDog(
                    locationModel,
                    outdoorStack,
                    outdoorDescription.AvatarId,
                    breedNumber,
                    position,
                    outdoorDescription.Rotation,
                    DogsModelDescription.GetDogOutdoorBehaviour(locationModel.Id, outdoorStack));
                _dogEnergyCalculator.Deactivate();
                _dogEnergyCalculator = new DogEnergyCalculator(_context, dogCharacter);
                _dogEnergyCalculator.Activate();
            }
        }

        // PORTED_RVA: 0x5cb1534
        public CharacterModel SpawnDog(
            LocationModel location,
            PetInventoryStack dogStack,
            string avatarId,
            int breedNumber,
            Vector3 position,
            float rotation,
            string behaviour,
            ProducerBlackboardLinks producerBlackboardLinks = null)
        {
            CharacterModel characterModel = GetOrCreateDogCharacterModel(dogStack, avatarId);
            characterModel.Stats["breed"].SetAmount(breedNumber);
            characterModel.SetRotation(new Vector3(0f, rotation, 0f), true);
            if (producerBlackboardLinks != null)
            {
                producerBlackboardLinks.Attach(characterModel.Blackboard);
            }
            if (!string.IsNullOrEmpty(behaviour))
            {
                characterModel.SetBehaviour(behaviour);
            }
            if (dogStack != null)
            {
                characterModel.Inventories.InventoryParts[0].Cells[0].Add(dogStack);
            }
            Characters.Characters characters = location.Get<Characters.Characters>("characters");
            characters.AddCreatedAvatar(characterModel, position);
            characterModel.InitPosition();
            return characterModel;
        }

        // PORTED_RVA: 0x5cb1e68
        public CharacterModel GetOrCreateUiDogCharacterModel(IPetInventoryStack stack)
        {
            string uid = stack.Uid.ToString();
            if (DogCharacterInfos.TryGetValue(uid, out DogCharacterInfo info))
            {
                return info.CharacterModel;
            }
            CharacterModel characterModel = GetOrCreateDogCharacterModel(stack, _description.DogDefault.AvatarId);
            PetInventoryStack petStack = (PetInventoryStack)stack;
            characterModel.Stats["breed"].SetAmount(DogViewHelper.GetBreedIndex(_context, petStack));
            characterModel.Inventories.InventoryParts[0].Cells[0].Add(petStack);
            return characterModel;
        }

        // PORTED_RVA: 0x5cb1b58
        private CharacterModel GetOrCreateDogCharacterModel(IPetInventoryStack stack, string avatarId)
        {
            if (stack == null)
            {
                return CreateDogCharacterInfo(avatarId, _context, EmptyRaw.Default, true).CharacterModel;
            }

            string uid = stack.Uid.ToString();
            if (!DogCharacterInfos.TryGetValue(uid, out DogCharacterInfo info))
            {
                info = CreateDogCharacterInfo(avatarId, _context, EmptyRaw.Default, false);
                if (DogsModelDescription.IsTrueFriend(stack))
                {
                    DogCharacterInfos.Add(uid, info);
                }
            }

            if (avatarId != info.AvatarId)
            {
                return RecreateDogCharacterModel(uid, avatarId, info);
            }
            return info.CharacterModel;
        }

        // PORTED_RVA: 0x5cb2644
        private CharacterModel RecreateDogCharacterModel(string uid, string avatarId, DogCharacterInfo dogCharacterInfo)
        {
            CharacterModel oldModel = dogCharacterInfo.CharacterModel;
            DogCharacterInfos.Remove(uid);
            DogCharacterInfo newInfo = CreateDogCharacterInfo(avatarId, _context, EmptyRaw.Default, false);
            CharacterModel newModel = newInfo.CharacterModel;
            newModel.Equip.CopyStacks(oldModel.Equip);
            newModel.Inventories.CopyStacks(oldModel.Inventories);
            newModel.SetSerializable(oldModel.IsSerializable);
            DogCharacterInfos.Add(uid, newInfo);
            return newModel;
        }

        // PORTED_RVA: 0x5cb2324
        private static DogCharacterInfo CreateDogCharacterInfo(string avatarId, EntityContext context, IDictionary<string, object> initNode, bool isSerializable)
        {
            CharacterModel characterModel = new CharacterModel(
                avatarId,
                context.References.Avatars[avatarId],
                context,
                initNode,
                true);
            DogCharacterInfo info = new DogCharacterInfo(avatarId, characterModel);
            AvatarViewDescription avatarView = context.References.AvatarsView[avatarId];
            info.CharacterModel.Init(
                avatarView.Name,
                context.Player.TimeNow,
                Random.Range(0, avatarView.PrefabsLocation.Count),
                null,
                context.Player,
                "");
            info.CharacterModel.SetSerializable(isSerializable);
            return info;
        }

        // PORTED_RVA: 0x5cb13b4
        private void TryDespawnDog(LocationModel location, string avatarId)
        {
            location.Get<Characters.Characters>("characters").TryRemoveAllCharactersWithAvatar(avatarId);
        }

        // PORTED_RVA: 0x5cb283c
        private void OnPetsWithYouAdded(IInventoryCell cell, IInventoryStack stack)
        {
            LocationModel home = _context.BattleContext.LocationsManager.GetLocation("home", 0);
            PetInventoryStack petStack = (PetInventoryStack)stack;
            DogSpawnDescription outdoorDescription = _description.DogOutdoorAtHomeDescription;
            int breedNumber = _context.References.DogBreeds.GetBreed(petStack.Description.Breed).BreedNumber;
            Vector3 position = outdoorDescription.Position.Generate(_context.Player, home);
            CharacterModel dogCharacter = SpawnDog(
                home,
                petStack,
                outdoorDescription.AvatarId,
                breedNumber,
                position,
                outdoorDescription.Rotation,
                DogsModelDescription.GetDogOutdoorBehaviour(home.Id, petStack));
            _dogEnergyCalculator.Deactivate();
            _dogEnergyCalculator = new DogEnergyCalculator(_context, dogCharacter);
            _dogEnergyCalculator.Activate();
        }

        // PORTED_RVA: 0x5cb2be8
        private void OnPetsWithYouRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            LocationModel home = _context.BattleContext.LocationsManager.GetLocation("home", 0);
            TryDespawnDog(home, _description.DogOutdoorAtHomeDescription.AvatarId);
            _dogEnergyCalculator.Deactivate();
        }

        // PORTED_RVA: 0x5cb2ce0
        private void OnPetsWalkAdded(IInventoryCell cell, IInventoryStack stack)
        {
            LocationModel home = _context.BattleContext.LocationsManager.GetLocation("home", 0);
            PetInventoryStack petStack = (PetInventoryStack)stack;
            DogSpawnDescription spawnDescription = _description.DogsAtHomeDescriptions[cell.CellIndex];
            int breedNumber = _context.References.DogBreeds.GetBreed(petStack.Description.Breed).BreedNumber;
            Vector3 position = spawnDescription.Position.Generate(_context.Player, home);
            SpawnDog(
                home,
                petStack,
                spawnDescription.AvatarId,
                breedNumber,
                position,
                spawnDescription.Rotation,
                DogsModelDescription.GetDogWalkAroundBehaviour(petStack));
        }

        // PORTED_RVA: 0x5cb2ff8
        private void OnPetsWalkRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            LocationModel home = _context.BattleContext.LocationsManager.GetLocation("home", 0);
            DogSpawnDescription spawnDescription = _description.DogsAtHomeDescriptions[cell.CellIndex];
            TryDespawnDog(home, spawnDescription.AvatarId);
        }

        // PORTED_RVA: 0x5cb3114
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (KeyValuePair<string, DogCharacterInfo> pair in DogCharacterInfos)
            {
                if (needNext)
                {
                    writer.NextValue();
                }
                writer.WriteKey(pair.Key);
                writer.WriteDictionaryStart();
                writer.WriteKeyValue("avatar_id", pair.Value.AvatarId);
                writer.NextValue();
                writer.WriteKeyValue("character", (ISerializableObject)pair.Value.CharacterModel);
                writer.WriteDictionaryEnd();
                needNext = true;
            }
            writer.WriteDictionaryEnd();
        }
    }
}
