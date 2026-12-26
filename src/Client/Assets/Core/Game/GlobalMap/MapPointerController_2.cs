// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapPointerController`2
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.GlobalMap.GlobalMapPoint;
using Assets.Core.Game.GlobalMap.Models;
using Extensions;

namespace Assets.Core.Game.GlobalMap
{
    public sealed class MapPointerController<TController, TContainer> : BaseCoreController
        where TController : GlobalMapPointController
        where TContainer : class, IGlobalMapPointContainer
    {
        private readonly GlobalMapPointsController.IPointProvider _provider;

        private readonly GlobalMapLocationDescription _mapLocationDescription;

        private readonly GlobalMapLocationPointsContainer _locationPointsContainer;

        private readonly Dictionary<string, IGlobalMapPointListView> _globalMapPointContainers;

        // PORTED_RVA: 0x7468bec
        // PORTED_RVA: 0x7468bf4
        public TController Controller { get; private set; }

        // PORTED_RVA: 0x7468bfc
        // PORTED_RVA: 0x7468c04
        public TContainer Container { get; private set; }

        // PORTED_RVA: 0x7468c0c
        // PORTED_RVA: 0x7468c14
        private IGlobalMapPointListView ContainerSource { get; set; }

        // PORTED_RVA: 0x7468c1c
        public MapPointerController(GlobalMapPointsController.IPointProvider provider, GlobalMapLocationDescription mapLocationDescription, GlobalMapLocationPointsContainer locationPointsContainer, Dictionary<string, IGlobalMapPointListView> globalMapPointContainers)
        {
            _provider = provider;
            _mapLocationDescription = mapLocationDescription;
            _locationPointsContainer = locationPointsContainer;
            _globalMapPointContainers = globalMapPointContainers;
        }

        // PORTED_RVA: 0x7468c90
        protected override void OnActivate()
        {
            (Container, ContainerSource) = GetPointContainerInfo();
            Controller = _provider.CreatePointController<TController>(_mapLocationDescription.Type, _mapLocationDescription, Container);
            Controller.Attach();
        }

        // PORTED_RVA: 0x7468dbc
        private (TContainer, IGlobalMapPointListView) GetPointContainerInfo()
        {
            GlobalMapLocationViewDescription globalMapLocationViewDescription = _provider.GameManager.References.GlobalMapsView[_provider.GameManager.Player.GlobalMapMovement.GlobalMapDescription.Id].Locations[_mapLocationDescription.Id];
            if (globalMapLocationViewDescription.Event.AsOptional().IsRight)
            {
                IGlobalMapPointListView globalMapPointListView = _globalMapPointContainers[globalMapLocationViewDescription.IsRepeatable ? "repeatable" : _mapLocationDescription.Type];
                return ((TContainer)globalMapPointListView.GetView(), globalMapPointListView);
            }
            return (_locationPointsContainer.Get(globalMapLocationViewDescription.Id) as TContainer, _locationPointsContainer);
        }

        // PORTED_RVA: 0x74691dc
        protected override void OnDeactivate()
        {
            Controller.Detach();
            ContainerSource.Free(Container);
        }
    }
}
