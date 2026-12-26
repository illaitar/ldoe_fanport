using System.Collections.Generic;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Ecs.Entity;
using Models.Enum;
using Models.Model.PrimitiveBuilder.PrimitiveWorkbenches.Recipes;

namespace Models.Model.PrimitiveBuilder.PrimitiveWorkbenches
{
    public class PrimitiveWorkbenchDescription : Identified, IPrimitiveWorkbenchDescription, IIdentified
    {
        public static readonly IPrimitiveWorkbenchDescription WoodworkingSawmill = new PrimitiveWorkbenchDescription("new_base_woodworking_workbench_sawmill", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.WoodworkingSawmillRecipePineBeam, PrimitiveWorkbenchRecipe.RecipeOakBeam }, "use_new_base_woodworking_workbench_sawmill_requirement");
        public static readonly IPrimitiveWorkbenchDescription WoodworkingGrinder = new PrimitiveWorkbenchDescription("new_base_woodworking_workbench_grinder", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.WoodworkingGrinderRecipeSawdust1, PrimitiveWorkbenchRecipe.RecipeRubble }, "use_new_base_woodworking_workbench_grinder_requirement");
        public static readonly IPrimitiveWorkbenchDescription WoodworkingPress = new PrimitiveWorkbenchDescription("new_base_woodworking_workbench_press", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.WoodworkingPressRecipeChipboard }, "use_new_base_woodworking_workbench_press_requirement");
        public static readonly IPrimitiveWorkbenchDescription FoundryCasting = new PrimitiveWorkbenchDescription("new_base_foundry_workbench_casting", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.FoundryCastingRecipeIronBillet, PrimitiveWorkbenchRecipe.RecipeCopperBillet }, "use_new_base_foundry_workbench_casting_requirement");
        public static readonly IPrimitiveWorkbenchDescription FoundryDrawing = new PrimitiveWorkbenchDescription("new_base_foundry_workbench_drawing", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.FoundryDrawingRecipeIronWire, PrimitiveWorkbenchRecipe.FoundryDrawingRecipeAluminiumWire, PrimitiveWorkbenchRecipe.RecipeCopperWire }, "use_new_base_foundry_workbench_drawing_requirement");
        public static readonly IPrimitiveWorkbenchDescription FoundryRolling = new PrimitiveWorkbenchDescription("new_base_foundry_workbench_rolling", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.FoundryRollingRecipeIronSheet }, "use_new_base_foundry_workbench_rolling_requirement");
        public static readonly IPrimitiveWorkbenchDescription FoundryLingering = new PrimitiveWorkbenchDescription("new_base_foundry_workbench_lingering", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.RecipeIronRod }, "use_new_base_foundry_workbench_lingering_requirement");
        public static readonly IPrimitiveWorkbenchDescription AssemblyAssembly = new PrimitiveWorkbenchDescription("new_base_assembly_workbench_assembly", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.AssemblyAssemblyRecipePineFrame, PrimitiveWorkbenchRecipe.RecipeOakFrame }, "use_new_base_assembly_workbench_assembly_requirement");
        public static readonly IPrimitiveWorkbenchDescription AssemblyMolding = new PrimitiveWorkbenchDescription("new_base_assembly_workbench_molding", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.AssemblyMoldingRecipeSlate }, "use_new_base_assembly_workbench_molding_requirement");
        public static readonly IPrimitiveWorkbenchDescription AssemblyPipeRolling = new PrimitiveWorkbenchDescription("new_base_assembly_workbench_pipe_rolling", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.AssemblyPipeRollingRecipeIronPipe }, "use_new_base_assembly_workbench_pipe_rolling_requirement");
        public static readonly IPrimitiveWorkbenchDescription AssemblyWelding = new PrimitiveWorkbenchDescription("new_base_assembly_workbench_welding", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.RecipeIronFrame }, "use_new_base_assembly_workbench_welding_requirement");
        public static readonly IPrimitiveWorkbenchDescription WorkshopMilling = new PrimitiveWorkbenchDescription("new_base_workshop_workbench_milling", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.WorkshopMillingRecipePineParts }, "use_new_base_workshop_workbench_milling_requirement");
        public static readonly IPrimitiveWorkbenchDescription WorkshopMontage = new PrimitiveWorkbenchDescription("new_base_workshop_workbench_montage", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.WorkshopMontageRecipeAluminiumCable }, "use_new_base_workshop_workbench_montage_requirement");
        public static readonly IPrimitiveWorkbenchDescription WorkshopLathe = new PrimitiveWorkbenchDescription("new_base_workshop_workbench_lathe", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.WorkshopLatheRecipeScrews, PrimitiveWorkbenchRecipe.WorkshopLatheRecipeIronParts }, "use_new_base_workshop_workbench_lathe_requirement");
        public static readonly IPrimitiveWorkbenchDescription WorkshopElectronics = new PrimitiveWorkbenchDescription("new_base_workshop_workbench_electronics", new IPrimitiveWorkbenchRecipe[] { PrimitiveWorkbenchRecipe.RecipeRotor, PrimitiveWorkbenchRecipe.RecipeCoil }, "use_new_base_workshop_workbench_electronics_requirement");

        private static Enum<IPrimitiveWorkbenchDescription> _enum;

        public static IEnum<IPrimitiveWorkbenchDescription> Enum => GetEnum();

        public Dictionary<string, IPrimitiveWorkbenchRecipe> Recipes { get; }
        private string UseRequirementId { get; }
        private Dictionary<string, int> FuelTable { get; }
        private bool IsFuelWorkbench { get; }

        private static Enum<IPrimitiveWorkbenchDescription> GetEnum()
        {
            return _enum ?? (_enum = new Enum<IPrimitiveWorkbenchDescription>());
        }

        private PrimitiveWorkbenchDescription(string id, IPrimitiveWorkbenchRecipe[] recipes, string useRequirementId = null, Dictionary<string, int> fuelTable = null)
            : base(id)
        {
            Recipes = new Dictionary<string, IPrimitiveWorkbenchRecipe>(recipes.Length);
            for (int i = 0; i < recipes.Length; i++)
            {
                IPrimitiveWorkbenchRecipe recipe = recipes[i];
                Recipes.Add(recipe.Id, recipe);
            }

            UseRequirementId = useRequirementId;
            FuelTable = fuelTable ?? new Dictionary<string, int>();
            IsFuelWorkbench = fuelTable != null;
            GetEnum().Add(this);
        }

        public IPrimitiveWorkbench BuildWorkBench(string workbenchGuid, IEntity entity)
        {
            return new PrimitiveWorkbench(workbenchGuid, this, entity);
        }
    }
}
