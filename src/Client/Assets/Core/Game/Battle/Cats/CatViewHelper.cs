// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatViewHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Threading.Tasks;
using Assets.Core.Manager;
using Assets.Core.Models.Avatar;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Cats;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Cats
{
    public static class CatViewHelper
    {
        // PORTED_RVA: 0x4be52b0
        public static CatViewGenerationData GetGenerationData(EntityContext context, ICatInventoryStack stack)
        {
            CatBreedDescription breed = context.References.CatsDescription.GetBreed(stack.Breed);
            int neck = breed != null ? breed.DefaultCollarIndex : -1;
            return new CatViewGenerationData(stack.Breed, stack.Color, neck, stack.Gender);
        }

        // PORTED_RVA: 0x4be4c10
        public static CatViewGenerationData GetGenerationData(EntityContext context, CharacterModel model)
        {
            int breedIndex = (int)model.Stats["breed"].GetAmount();
            int color = (int)model.Stats["color"].GetAmount();
            int gender = (int)model.Stats["gender"].GetAmount();
            CatBreedDescription breed = context.References.CatsDescription.GetBreed(breedIndex);
            int neck = breed != null ? breed.DefaultCollarIndex : -1;
            return new CatViewGenerationData(breedIndex, color, neck, gender);
        }

        // PORTED_RVA: 0x4be54c8
        public static CharacterModel SpawnCat(GameManager manager, LocationModel location, ICatInventoryStack stack, string avatarId, Vector3 position, float rotation, string behaviour)
        {
            Characters characters = location.Get<Characters>("characters");
            AvatarDescription avatarDesc = manager.References.Avatars[avatarId];
            AvatarViewDescription avatarViewDesc = manager.References.AvatarsView[avatarId];
            string uId = characters.GetNewUniqueIndex();
            CharacterModel character = new CharacterModel(uId, avatarDesc, location.Context, EmptyRaw.Default);
            character.Init(
                avatarViewDesc.Name,
                location.Context.Player.TsNow.Now,
                Random.Range(0, avatarViewDesc.PrefabsLocationAddressable.Count),
                location,
                location.Context.Player,
                "");
            character.SetRotation(new Vector3(0f, rotation, 0f));
            character.SetSerializable(false);
            character.Stats["breed"].SetAmount(stack.Breed);
            character.Stats["color"].SetAmount(stack.Color);
            character.Stats["gender"].SetAmount(stack.Gender);
            if (!string.IsNullOrEmpty(behaviour))
            {
                character.SetBehaviour(behaviour);
            }
            characters.AddCreatedAvatar(character, position);
            character.InitPosition();
            return character;
        }

        // PORTED_RVA: 0x65ca440
        public static T CreateCatUiController<T>(GameManager manager, ICatInventoryStack catStack, Transform root) where T : CatUiControllerBase
        {
            CatBreedDescription breed = manager.References.CatsDescription.GetBreed(catStack.Breed);
            if (breed == null)
            {
                return null;
            }
            string controllerId = catStack is KittenInventoryStack ? breed.UiKittenControllerId : breed.UiCatControllerId;
            if (string.IsNullOrEmpty(controllerId))
            {
                return null;
            }
            T controller = manager.CacheManager.Take<T>(CacheType.Object, controllerId);
            controller.Transform.SetParent(root, false);
            controller.SetLayer(root.gameObject.layer);
            controller.Init(catStack, manager);
            return controller;
        }

        // PORTED_RVA: 0x65ca628
        public static async Task<T> CreateCatUiControllerAsync<T>(GameManager manager, ICatInventoryStack catStack, Transform root) where T : CatUiControllerBase
        {
            CatBreedDescription breed = manager.References.CatsDescription.GetBreed(catStack.Breed);
            if (breed == null)
            {
                return null;
            }
            string controllerId = catStack is KittenInventoryStack ? breed.UiKittenControllerId : breed.UiCatControllerId;
            if (string.IsNullOrEmpty(controllerId))
            {
                return null;
            }
            T controller = await manager.CacheManager.TakeAsync<T>(CacheType.Object, controllerId);
            controller.Transform.SetParent(root, false);
            controller.SetLayer(root.gameObject.layer);
            controller.Init(catStack, manager);
            return controller;
        }
    }
}
