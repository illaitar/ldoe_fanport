// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.DogsWithTrueFriendCountParameterDescription
using System.Linq;
using Assets.Core.Extensions;

namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public sealed class DogsWithTrueFriendCountParameterDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsEventParameterDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x58c55b4
        public DogsWithTrueFriendCountParameterDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x58c55bc
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<string, object>> GetAsync(global::Assets.Core.Manager.GameManager manager)
        {
            if (!global::Client.Helpers.UpgradeBuildingHelper.TryGetBuildingsOrNextGrade(manager.References, manager.LocationsManager.Current, "workbench_dog_enclosure", out global::System.Collections.Generic.IList<global::Assets.Core.Models.Builder.Building.IFurnitureBuilding> buildings))
            {
                return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, 0));
            }

            global::Assets.Core.Models.Builder.Workbench.PetWorkbench workbench = buildings[0].Get<global::Assets.Core.Models.Builder.Workbench.PetWorkbench>("workbench");
            using (workbench.AllInventories.ToListFromPool(out global::System.Collections.Generic.List<global::Assets.Core.Models.InventoryModels.IInventories> inventories))
            {
                inventories.Add(manager.Player.PlayerInventories.Get("pets_walk_around"));
                inventories.Add(manager.Player.PlayerInventories.Get("pets_with_you"));
                int count = inventories
                    .SelectMany(inventory => inventory.Cells)
                    .Count(cell => cell.Stack is global::Assets.Core.Models.InventoryModels.InventoryStack.PetInventoryStack petStack && petStack.Perks.Contains("dog_outdoor_perk"));
                return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, count));
            }
        }
    }
}
