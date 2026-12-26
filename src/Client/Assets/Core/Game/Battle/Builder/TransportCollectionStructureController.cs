// PORTED_CLASS: Assets.Core.Game.Battle.Builder.TransportCollectionStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class TransportCollectionStructureController : global::Assets.Core.Game.Battle.Builder.CollectionStructureController
    {
        // PORTED_RVA: 0x4c4a648
        protected override void OnCollectionIsCompleted()
        {
            Manager.SoundManager.PlaySound("sounds_other_hard_craft_complete");
            global::Assets.Core.Game.Battle.Builder.TransportCollectionStructureContainer container = (global::Assets.Core.Game.Battle.Builder.TransportCollectionStructureContainer)Container;
            global::Assets.Core.Models.Builder.Building.CollectionFurnitureBuildingDescription description = (global::Assets.Core.Models.Builder.Building.CollectionFurnitureBuildingDescription)Building.Description;
            global::Assets.Core.Models.Builder.Collections.TransportCollectionDescription transportDescription = Manager.References.BuilderCollections.Get<global::Assets.Core.Models.Builder.Collections.TransportCollectionDescription>(description.CollectionId);
            Building.Description.RemoveReward.Award(Manager.Player, null);
            BuilderController.BattleController.BattleTransportsController.CreatePlayerTransportInPosition(transportDescription.TransportId, container.TransportRoot.position, container.TransportRoot.rotation.eulerAngles);
            _ = BuilderController.FurnitureDestroyInModel(new global::Assets.Core.Game.Battle.Builder.BuilderCellCoords(Building.X, Building.Y), true, false);
        }

        // PORTED_RVA: 0x4c4ab80
        public TransportCollectionStructureController()
        {
        }
    }
}
