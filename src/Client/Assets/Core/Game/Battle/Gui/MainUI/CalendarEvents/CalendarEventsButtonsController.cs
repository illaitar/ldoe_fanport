// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents.CalendarEventsButtonsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents
{
    public class CalendarEventsButtonsController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents.CalendarEventsButtonsContainer _container;
        private readonly bool _createContainers;
        private readonly global::Assets.Core.Game.Dialogs.EventCalendar.Core.Models.EventCalendarModel _eventCalendar;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents.CalendarEventButtonController> _buttonControllers = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents.CalendarEventButtonController>();
        private readonly global::Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents.CalendarEventButtonContainer _containerPrefab;
        private global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items.IEventCalendarItemModel> _currentEventModels = global::System.Array.Empty<global::Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items.IEventCalendarItemModel>();
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _activeRequirement;
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver _activeRequirementObserver;

        // PORTED_RVA: 0x4cf2f54
        public CalendarEventsButtonsController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents.CalendarEventsButtonsContainer container, string containerPrefabAddressable = "")
        {
            _manager = manager;
            _container = container;
            if (!string.IsNullOrEmpty(containerPrefabAddressable))
            {
                _containerPrefab = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Character).Get<global::UnityEngine.GameObject>(containerPrefabAddressable).GetComponent<global::Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents.CalendarEventButtonContainer>();
            }
            _eventCalendar = _manager.Player.EventCalendar;
        }

        // PORTED_RVA: 0x4cf313c
        protected override void OnActivate()
        {
            _activeRequirement = _manager.References.CalendarDescription.PriorityUiBlockActiveRequirement;
            _activeRequirementObserver = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver>(_activeRequirement.Type, new object[] { _manager.Player, _activeRequirement });
            UpdateControllers();
            _activeRequirementObserver.Changed += OnActiveRequirementChanged;
            _activeRequirementObserver.Attach();
            _eventCalendar.EventChanged += OnCalendarItemChanged;
        }

        // PORTED_RVA: 0x4cf39cc
        protected override void OnDeactivate()
        {
            _eventCalendar.EventChanged -= OnCalendarItemChanged;
            _activeRequirementObserver.Detach();
            _activeRequirementObserver.Changed -= OnActiveRequirementChanged;
            _activeRequirementObserver = null;
            DisposeControllers();
        }

        // PORTED_RVA: 0x4cf3d8c
        private void OnActiveRequirementChanged(global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver observer)
        {
            UpdateBlockVisibility();
        }

        // PORTED_RVA: 0x4cf3d90
        private void UpdateBlockVisibility()
        {
            bool visible = _currentEventModels.Count > 0 && _activeRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            _container.Root.SetSafeActive(visible);
        }

        // PORTED_RVA: 0x4cf34d8
        private void UpdateControllers()
        {
            var sortedEvents = GetSortedEvents().ToList();
            for (int i = 0; i < sortedEvents.Count; i++)
            {
                if (_containerPrefab == null && i >= _container.ButtonsContainersList.Count)
                {
                    break;
                }

                if (i >= _currentEventModels.Count || sortedEvents[i] != _currentEventModels[i])
                {
                    if (i >= _container.ButtonsContainersList.Count)
                    {
                        _container.ButtonsContainersList.Add(global::UnityEngine.Object.Instantiate(_containerPrefab, _container.ButtonsRoot));
                    }

                    var controller = new global::Assets.Core.Game.Battle.Gui.MainUI.CalendarEvents.CalendarEventButtonController(_manager, _container.ButtonsContainersList[i], sortedEvents[i]);
                    if (i < _buttonControllers.Count)
                    {
                        _buttonControllers[i].Deactivate();
                        _buttonControllers[i] = controller;
                    }
                    else
                    {
                        _buttonControllers.Add(controller);
                    }
                    controller.Activate();
                }
            }

            for (int i = _buttonControllers.Count - 1; i >= sortedEvents.Count; i--)
            {
                _buttonControllers[i].Deactivate();
                _buttonControllers.RemoveAt(i);
            }

            _currentEventModels = sortedEvents;
            UpdateBlockVisibility();
        }

        // PORTED_RVA: 0x4cf3ba4
        private void DisposeControllers()
        {
            foreach (var controller in _buttonControllers)
            {
                controller.Deactivate();
            }
            _buttonControllers.Clear();
            _currentEventModels = global::System.Array.Empty<global::Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items.IEventCalendarItemModel>();
        }

        // PORTED_RVA: 0x4cf4178
        private void OnCalendarItemChanged(global::Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items.IEventCalendarItemModel obj)
        {
            UpdateControllers();
        }

        // PORTED_RVA: 0x4cf3f20
        private global::System.Linq.IOrderedEnumerable<global::Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items.IEventCalendarItemModel> GetSortedEvents()
        {
            return _eventCalendar.GetActiveEvents()
                .Where(model => model.Description.ShowInPriorityUiBlock)
                .OrderBy(eventModel => eventModel.Description.EndTsAmount.Generate(_manager.Player, _manager.EntityContext.Arguments))
                .ThenBy(eventModel => eventModel.Description.PreviewEventDescription.SortOrder);
        }
    }
}
