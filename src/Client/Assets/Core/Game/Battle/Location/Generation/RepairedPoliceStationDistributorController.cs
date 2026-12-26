// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.RepairedPoliceStationDistributorController
using Assets.Core.Models.Builder.Collections;
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class RepairedPoliceStationDistributorController : global::Assets.Core.Game.Battle.Location.Generation.PoliceStationDistributorController
    {
        private global::Assets.Core.Models.Builder.Collections.IBuildingCollection _buildingCollection;

        // PORTED_RVA: 0x4adb008
        public override void Init(global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer container, global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject, global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Manager.IViewContext viewContext)
        {
            base.Init(container, locationObject, context, viewContext);
            _buildingCollection = _context.Player.Collections.Get<IBuildingCollection>(LootModel.LocationObjectId);
            _buildingCollection.Completed += OnCollectionCompleted;
            UpdateMesh();
        }

        // PORTED_RVA: 0x4adb350
        private void OnCollectionCompleted(global::Assets.Core.Models.Builder.Collections.IBuildingCollection collection)
        {
            UpdateMesh();
        }

        // PORTED_RVA: 0x4adb178
        private void UpdateMesh()
        {
            if (ConveyorContainer.RepairedGO != null)
            {
                ConveyorContainer.RepairedGO.SetSafeActive(_buildingCollection.IsCompleted);
            }
            if (ConveyorContainer.BrokenGO != null)
            {
                ConveyorContainer.BrokenGO.SetSafeActive(!_buildingCollection.IsCompleted);
            }
        }

        // PORTED_RVA: 0x4adb354
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            if (!_buildingCollection.IsCompleted)
            {
                return true;
            }
            return base.CheckUse(model);
        }

        // PORTED_RVA: 0x4adb414
        public override void Dispose()
        {
            base.Dispose();
            _buildingCollection.Completed -= OnCollectionCompleted;
        }

        // PORTED_RVA: 0x4adb510
        public RepairedPoliceStationDistributorController()
        {
        }
    }
}
