// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuildingDamageInitController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BuildingDamageInitController
    {
        private readonly global::Assets.Core.Game.Battle.Builder.BuilderStructureContainer _container;
        private global::Core.Game.Battle.Builder.WallDamageController _damageController;

        // PORTED_RVA: 0x4c1a5b0
        public BuildingDamageInitController(global::Assets.Core.Game.Battle.Builder.BuilderStructureContainer container)
        {
            _container = container;
            _damageController = _container.WallDamageController;
        }

        // PORTED_RVA: 0x4c1bb2c
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Builder.Building.IBuilding building)
        {
            if (_damageController != null)
            {
                _damageController.Init(manager, building);
            }
        }

        // PORTED_RVA: 0x4c1d1b8
        public void Dispose()
        {
            if (_damageController != null)
            {
                _damageController.Dispose();
            }
        }
    }
}
