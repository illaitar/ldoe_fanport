// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.ComponentsObjectController
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObject.View;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects
{
    public class ComponentsObjectController : LocationObjectController
    {
        private const string _roofComponentType = "roof";
        protected readonly ILocationObjectContainer _container;
        protected readonly LocationObjectModel _locationObjectModel;
        private readonly List<IObjectComponentController> _components = new List<IObjectComponentController>();

        // PORTED_RVA: 0x4ae29a8
        public ComponentsObjectController(ILocationObjectContainer container, LocationObjectModel locationObject, BattleContext context)
            : base(locationObject, context)
        {
            _container = container;
            _locationObjectModel = locationObject;
        }

        // PORTED_RVA: 0x4ae2a6c
        protected override void OnInit()
        {
            CreateComponentControllers();
        }

        // PORTED_RVA: 0x4ae2a88
        private void CreateComponentControllers()
        {
            foreach (KeyValuePair<string, IObjectComponentDescription> pair in _locationObjectModel.Description.Components)
            {
                if (pair.Value.CreateController)
                {
                    _components.Add(FactoryManager.Factory.Build<IObjectComponentController>(
                        pair.Value.Type,
                        _context,
                        _container,
                        _locationObjectModel,
                        pair.Value));
                }
            }

            LocationObjectViewDescription viewDescription = _context.References.LocationObjectsViews[_locationObjectModel.Description.Id];
            if (viewDescription.AdditionalComponents != null)
            {
                foreach (KeyValuePair<string, string> pair in viewDescription.AdditionalComponents)
                {
                    CreatePlaceOverrideController(pair.Value, pair.Key);
                }
            }

            CreatePlaceOverrideController(_locationObjectModel.RoofComponentId, _roofComponentType);

            foreach (IObjectComponentController component in _components)
            {
                component.Init();
            }
        }

        // PORTED_RVA: 0x4ae3498
        private void CreatePlaceOverrideController(string componentId, string expectedType)
        {
            if (string.IsNullOrEmpty(componentId))
            {
                return;
            }

            if (!_context.References.LocationObjectComponents.TryGetValue(componentId, out IObjectComponentDescription description))
            {
                return;
            }

            if (description.Type != expectedType)
            {
                return;
            }

            if (!description.CreateController)
            {
                return;
            }

            if (HasControllerOfType(description.Type))
            {
                return;
            }

            _components.Add(FactoryManager.Factory.Build<IObjectComponentController>(
                description.Type,
                _context,
                _container,
                _locationObjectModel,
                description));
        }

        // PORTED_RVA: 0x4ae38f0
        private bool HasControllerOfType(string type)
        {
            foreach (KeyValuePair<string, IObjectComponentDescription> pair in _locationObjectModel.Description.Components)
            {
                if (pair.Value.CreateController && pair.Value.Type == type)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4ae3b60
        private void DisposeComponentControllers()
        {
            foreach (IObjectComponentController component in _components)
            {
                component.Dispose();
            }

            _components.Clear();
        }

        // PORTED_RVA: 0x4ae3d38
        protected override void OnDispose()
        {
            DisposeComponentControllers();
        }
    }
}
