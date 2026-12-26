// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.StringPropertiesComponentController
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocalTimers;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public sealed class StringPropertiesComponentController : LocationObjectModelComponentController<StringPropertiesComponentDescription>
    {
        private readonly IStringPropertiesComponentContainer _container;
        private IObserverLocalTimer _resetTimer;

        // PORTED_RVA: 0x4b1dbc8
        public StringPropertiesComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, StringPropertiesComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (IStringPropertiesComponentContainer)container;
        }

        // PORTED_RVA: 0x4b1dca8
        protected override void OnInit()
        {
            foreach (string propertyId in ComponentDescription.PropertiesIds)
            {
                _locationObject.GetProperty<StringProperty>(propertyId).Changed += OnPropertyChanged;
            }
            _context.Player.Context.LocalTimersStorage.TryGetTimer(ComponentDescription.GetResetLocalTimerId(_locationObject), out _resetTimer);
            if (_resetTimer.IsCompleted)
            {
                ResetProperties();
            }
            _resetTimer.Completed += OnResetTimerCompleted;
            UpdateView();
        }

        // PORTED_RVA: 0x4b1e30c
        private void OnPropertyChanged(IProperty property)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4b1e310
        private void OnResetTimerCompleted(ILocalTimer resetTimer)
        {
            ResetProperties();
            UpdateView();
        }

        // PORTED_RVA: 0x4b1e02c
        private void ResetProperties()
        {
            foreach (string propertyId in ComponentDescription.PropertiesIds)
            {
                _locationObject.GetProperty<StringProperty>(propertyId).Value = string.Empty;
            }
            _resetTimer.Reset(ComponentDescription.ResetGlobalTimerId);
        }

        // PORTED_RVA: 0x4b1e254
        private void UpdateView()
        {
            _container.UpdateView(_locationObject, ComponentDescription.PropertiesIds);
        }

        // PORTED_RVA: 0x4b1e328
        protected override void OnDispose()
        {
            _resetTimer.Completed -= OnResetTimerCompleted;
            foreach (string propertyId in ComponentDescription.PropertiesIds)
            {
                _locationObject.GetProperty<StringProperty>(propertyId).Changed -= OnPropertyChanged;
            }
        }
    }
}
