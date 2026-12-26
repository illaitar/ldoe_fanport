// PORTED_CLASS: Assets.Core.Helpers.DogViewHelper
namespace Assets.Core.Helpers
{
    public static class DogViewHelper
    {
        // PORTED_RVA: 0x5b4f338
        public static int GetBreedIndex(global::Assets.Core.Models.Entity.EntityContext context, global::Assets.Core.Models.InventoryModels.InventoryStack.IPetInventoryStack stack)
        {
            return context.References.DogBreeds.GetBreed(stack.PetDescription.Breed).BreedNumber;
        }

        // PORTED_RVA: 0x5b4f478
        public static global::Assets.Core.Game.Battle.Pets.DogGenerationData GetGenerationData(global::Assets.Core.Models.Entity.EntityContext context, global::Assets.Core.Models.InventoryModels.InventoryStack.IPetInventoryStack stack)
        {
            return GetGenerationData(context, context.Player.DogsModel.GetOrCreateUiDogCharacterModel(stack));
        }

        // PORTED_RVA: 0x5b4f4e8
        public static global::Assets.Core.Game.Battle.Pets.DogGenerationData GetGenerationData(global::Assets.Core.Models.Entity.EntityContext context, global::Assets.Core.Models.Characters.CharacterModel model)
        {
            int gender = GetGenderIndex(context, model);
            int color = GetColorIndex(context, model);
            global::Assets.Core.Game.Battle.Pets.DogBodyParts bodyParts = GetBodyParts(context, model);
            return new global::Assets.Core.Game.Battle.Pets.DogGenerationData(gender, bodyParts.Body, color, bodyParts.Chest, bodyParts.Neck);
        }

        // PORTED_RVA: 0x5b503e8
        public static global::Assets.Core.Game.Battle.Pets.DogGenerationData GetPuppyGenerationData(global::Assets.Core.Models.Entity.EntityContext context, global::Assets.Core.Models.InventoryModels.InventoryStack.IPetInventoryStack stack)
        {
            int gender = stack.Gender;
            int breed = GetBreedIndex(context, stack);
            int color = GetColorIndex(context, stack);
            return new global::Assets.Core.Game.Battle.Pets.DogGenerationData(gender, breed, color, -1, -1);
        }

        // PORTED_RVA: 0x5b4f558
        private static int GetGenderIndex(global::Assets.Core.Models.Entity.EntityContext context, global::Assets.Core.Models.Characters.CharacterModel model)
        {
            if (!model.Inventories.IsEmpty())
            {
                return ((global::Assets.Core.Models.InventoryModels.InventoryStack.PetInventoryStack)model.Inventories.InventoryParts[0].Cells[0].Stack).Gender;
            }

            global::System.Collections.Generic.IDictionary<string, object> paramNode = context.References.AvatarsView[model.AvatarDescription.Id].ParamNode;
            if (paramNode.Count > 0 && paramNode.ContainsKey("gender"))
            {
                return global::Extensions.RawNodeExtension.GetInt(paramNode, "gender", 0);
            }

            return (int)model.Stats["dog_gender"].GetAmount();
        }

        // PORTED_RVA: 0x5b505c8
        private static int GetBreedIndex(global::Assets.Core.Models.Characters.CharacterModel model)
        {
            return (int)model.Stats["breed"].GetAmount();
        }

        // PORTED_RVA: 0x5b504e0
        private static int GetColorIndex(global::Assets.Core.Models.Entity.EntityContext context, global::Assets.Core.Models.InventoryModels.InventoryStack.IPetInventoryStack stack)
        {
            return context.References.PetColorsView[stack.Color].MaterialIndex;
        }

        // PORTED_RVA: 0x5b4fa98
        private static int GetColorIndex(global::Assets.Core.Models.Entity.EntityContext context, global::Assets.Core.Models.Characters.CharacterModel model)
        {
            if (!model.Inventories.IsEmpty())
            {
                return GetColorIndex(context, (global::Assets.Core.Models.InventoryModels.InventoryStack.PetInventoryStack)model.Inventories.InventoryParts[0].Cells[0].Stack);
            }

            global::System.Collections.Generic.IDictionary<string, object> paramNode = context.References.AvatarsView[model.AvatarDescription.Id].ParamNode;
            string colorKey;
            if (paramNode.Count > 0)
            {
                colorKey = global::Extensions.RawNodeExtension.GetString(paramNode, "color", "0");
            }
            else
            {
                colorKey = ((int)model.Stats["dog_color"].GetAmount()).ToString();
            }

            return context.References.PetColorsView[colorKey].MaterialIndex;
        }

        // PORTED_RVA: 0x5b4ffd4
        private static global::Assets.Core.Game.Battle.Pets.DogBodyParts GetBodyParts(global::Assets.Core.Models.Entity.EntityContext context, global::Assets.Core.Models.Characters.CharacterModel model)
        {
            int breedIndex = GetBreedIndex(model);
            int defaultCollar = context.References.DogBreeds.GetBreedByNumber(breedIndex).DefaultCollarIndex;
            global::Assets.Core.Game.Battle.Pets.DogBodyParts result = new global::Assets.Core.Game.Battle.Pets.DogBodyParts(breedIndex, -1, defaultCollar);
            foreach (global::Assets.Core.Models.InventoryModels.InventoryCell.TagInventoryCell cell in model.TaggedEquip.Values)
            {
                if (!cell.IsEmpty() && context.References.DogSkinViewDescriptions.ContainsKey(cell.Stack.Id))
                {
                    global::Assets.Core.Game.Battle.Pets.DogBodyParts skinParts = context.References.DogSkinViewDescriptions[cell.Stack.Id].GetBodyPartsByBreed(breedIndex);
                    if (skinParts.Body >= 0)
                    {
                        result.Body = skinParts.Body;
                    }

                    if (skinParts.Chest >= 0)
                    {
                        result.Chest = skinParts.Chest;
                    }

                    if (skinParts.Neck >= 0)
                    {
                        result.Neck = skinParts.Neck;
                    }
                }
            }

            return result;
        }
    }
}
