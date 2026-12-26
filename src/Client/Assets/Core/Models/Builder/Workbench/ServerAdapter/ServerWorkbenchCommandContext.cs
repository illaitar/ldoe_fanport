// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.ServerAdapter.ServerWorkbenchCommandContext
namespace Assets.Core.Models.Builder.Workbench.ServerAdapter
{
    public readonly struct ServerWorkbenchCommandContext : IServerWorkbenchCommandContext
    {
        // PORTED_RVA: 0x5eaf5e4
        public string GridId { get; }

        // PORTED_RVA: 0x5eaf5ec
        public string WorkbenchGuid { get; }

        // PORTED_RVA: 0x5eaf5f4
        public string WorkbenchId { get; }

        // PORTED_RVA: 0x5eaf5fc
        public string RecipeId { get; }

        // PORTED_RVA: 0x5eaf604
        public string FuelResourceId { get; }

        // PORTED_RVA: 0x5eaf60c
        public static IServerWorkbenchCommandContext GetStartWorkbenchContext(
            string gridId,
            string buildingId,
            string workbenchType,
            string recipeId,
            string fuelResourceId)
        {
            return new ServerWorkbenchCommandContext(gridId, buildingId, workbenchType, recipeId, fuelResourceId);
        }

        // PORTED_RVA: 0x5eaf6f8
        public static IServerWorkbenchCommandContext GetCommonWorkbenchContext(
            string gridId,
            string buildingId,
            string workbenchType)
        {
            return new ServerWorkbenchCommandContext(gridId, buildingId, workbenchType);
        }

        // PORTED_RVA: 0x5eaf808
        public static IServerWorkbenchCommandContext GetMoveWorkbenchProgressContext(
            string gridId,
            string buildingId,
            string workbenchType,
            string recipeId)
        {
            return new ServerWorkbenchCommandContext(gridId, buildingId, workbenchType, recipeId, string.Empty);
        }

        // PORTED_RVA: 0x5eaf78c
        private ServerWorkbenchCommandContext(string gridId, string workbenchGuid, string workbenchId)
        {
            GridId = gridId;
            WorkbenchGuid = workbenchGuid;
            WorkbenchId = workbenchId;
            RecipeId = string.Empty;
            FuelResourceId = string.Empty;
        }

        // PORTED_RVA: 0x5eaf6b8
        private ServerWorkbenchCommandContext(
            string gridId,
            string workbenchGuid,
            string workbenchId,
            string recipeId,
            string fuelResourceId)
            : this(gridId, workbenchGuid, workbenchId)
        {
            RecipeId = recipeId;
            FuelResourceId = fuelResourceId;
        }
    }
}
