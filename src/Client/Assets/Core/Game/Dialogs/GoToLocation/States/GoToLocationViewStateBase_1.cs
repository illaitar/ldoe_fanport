// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.GoToLocationViewStateBase`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.GoToLocation.States.Movements;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs.GoToLocation.States
{
    public abstract class GoToLocationViewStateBase<T> : BaseCoreController, IGoToLocationViewState, IController where T : LocationRequirementDescription
    {
        protected readonly GameManager _manager;
        protected readonly GoToLocationDialogContainer _container;
        protected readonly GlobalMapLocationDescription _locationDescription;
        protected readonly GlobalMapLocationViewDescription _mapLocationViewDescription;
        protected readonly T _requirementDescription;

        // PORTED_RVA: 0x6c0a4a4
        // PORTED_RVA: 0x6c0a548
        public event Action Closed = delegate { };

        // PORTED_RVA: 0x6c0a544
        protected GoToLocationViewStateBase(
            GameManager manager,
            GoToLocationDialogContainer container,
            GlobalMapLocationDescription locationDescription,
            T requirementDescription)
        {
            _manager = manager;
            _container = container;
            _locationDescription = locationDescription;
            GlobalMapViewDescription globalMapView = _manager.References.GlobalMapsView[_manager.Player.GlobalMapMovement.GlobalMapDescription.Id];
            _mapLocationViewDescription = globalMapView.Locations[_locationDescription.Id];
            _requirementDescription = requirementDescription;
        }

        // PORTED_RVA: 0x6c0a5ec
        public virtual void UpdateView()
        {
        }

        // PORTED_RVA: 0x6c0a5f0
        protected void CallClosed()
        {
            Closed.Invoke();
        }

        // PORTED_RVA: 0x6c0a610
        protected void InitAutoPass()
        {
            foreach (MovementControllerBase controller in _container.AutoPassControllers)
            {
                controller.MovementStarted += CallClosed;
                controller.Init(_manager, _locationDescription);
            }
        }

        // PORTED_RVA: 0x6c0a938
        protected void DisposeAutoPass()
        {
            foreach (MovementControllerBase controller in _container.AutoPassControllers)
            {
                controller.MovementStarted -= CallClosed;
                controller.Dispose();
            }
        }
    }
}
