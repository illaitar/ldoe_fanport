// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuildingComponentsObjectController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public sealed class BuildingComponentsObjectController
    {
        private readonly global::Assets.Core.Models.Users.LocationObject.BattleContext _context;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer _container;
        private readonly global::Assets.Core.Models.Builder.Building.IBuilding _building;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.IObjectComponentController> _components = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.IObjectComponentController>();

        // PORTED_RVA: 0x4c1b5bc
        public BuildingComponentsObjectController(global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Builder.Building.IBuilding building, global::Assets.Core.Models.Users.LocationObject.BattleContext context)
        {
            _context = context;
            _container = container;
            _building = building;
        }

        // PORTED_RVA: 0x4c1b688
        public void Init()
        {
            CreateComponentControllers();
            foreach (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.IObjectComponentController component in _components)
            {
                component.Init();
            }
        }

        // PORTED_RVA: 0x4c1e1d0
        private void CreateComponentControllers()
        {
            if (_context.References.LocationObjectDescriptions.TryGetValue(_building.LocationObjectId, out global::Assets.Core.Models.Users.LocationObject.LocationObjectDescription locationObjectDescription))
            {
                foreach (global::System.Collections.Generic.KeyValuePair<string, global::Assets.Core.Models.Users.ObjectComponents.IObjectComponentDescription> kv in locationObjectDescription.Components)
                {
                    if (kv.Value is global::Assets.Core.Models.Users.ObjectComponents.IBuildingComponentDescription && kv.Value.CreateController)
                    {
                        global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.IObjectComponentController component = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.IObjectComponentController>(kv.Value.Type, _context, _container, _building, kv.Value);
                        _components.Add(component);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4c1cad0
        public void Dispose()
        {
            foreach (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.IObjectComponentController component in _components)
            {
                component.Dispose();
            }

            _components.Clear();
        }
    }
}
