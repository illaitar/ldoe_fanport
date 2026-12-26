// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ReplaceCollectionStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class ReplaceCollectionStructureController : global::Assets.Core.Game.Battle.Builder.CollectionStructureController
    {
        // PORTED_RVA: 0x4c45c94
        protected override async void OnCollectionIsCompleted()
        {
            global::Assets.Core.Models.Builder.Building.IBuilding building = Building;
            global::Assets.Core.Game.Battle.Builder.BuilderController builderController = BuilderController;
            global::Assets.Core.Models.Builder.IBuilderModel builderModel = builderController.LocationModel.BuilderModel;
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddDouble("pos_x", Transform.position.x);
            args.AddDouble("pos_y", Transform.position.y);
            args.AddDouble("pos_z", Transform.position.z);
            args.AddDouble("rotation", Transform.localEulerAngles.y);
            args.AddEntity("location", builderController.LocationModel);
            building.Description.RemoveReward.Award(Manager.Player, args);
            _ = builderController.FurnitureDestroyInModel(new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(building.X, building.Y), true, false);
            global::Assets.Core.Game.Battle.Builder.BuilderCellCoords coords = new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(building.X, building.Y);
            global::Assets.Core.Models.Builder.Building.CollectionFurnitureBuildingDescription description = building.GetTypedDescription<global::Assets.Core.Models.Builder.Building.CollectionFurnitureBuildingDescription>();
            if (!string.IsNullOrEmpty(description.ReplaceFurnitureId))
            {
                global::Assets.Core.Models.Builder.Building.Views.StructureView structureView = Manager.References.FurnitureViews[description.ReplaceFurnitureId];
                int rotationIndex = building.RotationIndex;
                global::Assets.Core.Models.Builder.Building.IFurnitureBuildingDescription furnitureDescription = building.Context.References.BuilderFurnitures[structureView.BaseStucture];
                global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Assets.Core.Models.Builder.Building.IFurnitureBuilding> result = await builderModel.BuildFurniture(building.Context.Player, builderController.LocationModel, coords.X, coords.Z, rotationIndex, furnitureDescription, false, true);
                if (result.IsRight)
                {
                    builderController.CompleteBuildingByCoords(result.AsRight, structureView, coords, rotationIndex);
                }
            }

            Manager.SoundManager.PlaySound("sounds_other_hard_craft_complete");
        }

        // PORTED_RVA: 0x4c45d40
        public ReplaceCollectionStructureController()
        {
        }
    }
}
