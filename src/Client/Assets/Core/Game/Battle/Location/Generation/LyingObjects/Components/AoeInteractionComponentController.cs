// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.AoeInteractionComponentController
using System;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class AoeInteractionComponentController : LocationObjectModelComponentController<AoeInteractionComponentDescription>
    {
        private readonly ObjectHealthComponentDescription _healthComponent;
        private string _healthComponentKey;
        private readonly ComponentDataProcessor _componentDataProcessor;

        // PORTED_RVA: 0x4b05364
        public AoeInteractionComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, AoeInteractionComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _healthComponentKey = "object_health";
            _healthComponent = FindHealthComponent(locationObject);
            _componentDataProcessor = new ComponentDataProcessor(_context.LocationModel, _locationObject);
        }

        // PORTED_RVA: 0x4b0547c
        private ObjectHealthComponentDescription FindHealthComponent(LocationObjectModel locationObject)
        {
            (bool found, ObjectHealthComponentDescription component) = GetComponent<ObjectHealthComponentDescription>(locationObject, _healthComponentKey);
            if (found)
            {
                return component;
            }
            throw new Exception("[AoeInteractionComponentController] incorrect description: LocationModel id: " + locationObject.Id + ", component type: " + _healthComponentKey);
        }

        // PORTED_RVA: 0x67e21d0
        private (bool, T) GetComponent<T>(LocationObjectModel model, string key) where T : class, IObjectComponentDescription
        {
            if (model.Description.Components.TryGetValue(key, out IObjectComponentDescription value))
            {
                if (value is T typed)
                {
                    return (true, typed);
                }
                return (false, null);
            }
            return (false, null);
        }

        // PORTED_RVA: 0x4b05564
        protected override void OnInit()
        {
            _locationObject.DataChanged += OnDataChanged;
        }

        // PORTED_RVA: 0x4b055f4
        private void OnDataChanged()
        {
            if (_componentDataProcessor.IsValueAchieved(ComponentDescription.CompletedData))
            {
                return;
            }
            if (_healthComponent.GetAmount(_context.LocationModel, _locationObject) > 0)
            {
                return;
            }
            LocationActionDescriptionBase description = _context.References.LocationActions[ComponentDescription.CompletedLocationAction];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(description.Type, description, _context, _context.Player, _locationObject);
            _context.LocationModel.Actions.AddAction(action);
            _componentDataProcessor.SetData(ComponentDescription.CompletedData);
            _locationObject.CallDataChanged();
        }

        // PORTED_RVA: 0x4b058ac
        protected override void OnDispose()
        {
            _locationObject.DataChanged -= OnDataChanged;
        }
    }
}
