// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.WaterConsumersBehaviourController
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public class WaterConsumersBehaviourController : LocationBehaviourControllerBase<WaterConsumersBehaviourDescription, SimpleBehaviourContext>
    {
        private WaterConsumersLocationComponent _consumersComponent;
        private BuildingOccupiedCellsLocationComponent _occupiedCellsComponent;
        private PipeWaterFlowLocationComponent _waterFlowComponent;
        private BuilderPipesLocationComponent _pipesComponent;

        // PORTED_RVA: 0x5d515a4
        public WaterConsumersBehaviourController(WaterConsumersBehaviourDescription behaviourDescription, SimpleBehaviourContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d51604
        protected override void OnInit()
        {
            _consumersComponent = BehaviourDescription.GetWaterConsumersComponent(BehaviourContext.BattleController.Location);
            _occupiedCellsComponent = BehaviourDescription.GetOccupiedCellsComponent(BehaviourContext.BattleController.Location);
            _waterFlowComponent = BehaviourDescription.GetPipeWaterFlowLocationComponent(BehaviourContext.BattleController.Location);
            _pipesComponent = BehaviourDescription.GetPipesLocationComponent(BehaviourContext.BattleController.Location);
        }

        // PORTED_RVA: 0x5d516e8
        protected override void OnBehaviourInit()
        {
            UpdateSourceChains();
            BehaviourDescription.UpdateConsumers(_consumersComponent, _occupiedCellsComponent, _waterFlowComponent);
        }

        // PORTED_RVA: 0x5d51d0c
        protected override void Attach()
        {
            _occupiedCellsComponent.OnBuildingAdded += OnBuildingAdded;
            _occupiedCellsComponent.OnBuildingRemoved += OnBuildingRemoved;
            _waterFlowComponent.OnChanged += OnPipeFlowChanged;
            _consumersComponent.ConsumptionChainChanged += OnConsumptionChainChanged;
            _pipesComponent.ChainChanged += OnChainChanged;
        }

        // PORTED_RVA: 0x5d51f0c
        private void OnConsumptionChainChanged(ConsumptionChain chain)
        {
            BehaviourDescription.OnConsumptionChainChanged(chain);
        }

        // PORTED_RVA: 0x5d51f58
        private void OnBuildingAdded(IFurnitureBuilding building, IEnumerable<int> cells)
        {
            BehaviourDescription.OnBuildingAdded(_consumersComponent, _waterFlowComponent, building, cells);
        }

        // PORTED_RVA: 0x5d51fbc
        private void OnBuildingRemoved(IFurnitureBuilding building, IEnumerable<int> cells)
        {
            BehaviourDescription.OnBuildingRemoved(_consumersComponent, building, cells);
        }

        // PORTED_RVA: 0x5d52014
        private void OnPipeFlowChanged(int cellIndex)
        {
        }

        // PORTED_RVA: 0x5d52018
        private void OnChainChanged()
        {
            UpdateSourceChains();
        }

        // PORTED_RVA: 0x5d51738
        private void UpdateSourceChains()
        {
            _consumersComponent.ClearAllSourceChains();
            HashSet<PipesChain> visited = new HashSet<PipesChain>();
            foreach (PipesChain chain in _pipesComponent.ExistChains)
            {
                if (!visited.Contains(chain))
                {
                    visited.Add(chain);
                    _consumersComponent.AddChain(chain);
                }
            }

            foreach ((IFurnitureBuilding building, IEnumerable<int> cells) in _occupiedCellsComponent.IterateBuildingCells())
            {
                _consumersComponent.AddBuildingEntry(building, cells);
            }
        }

        // PORTED_RVA: 0x5d5201c
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d52020
        protected override void Detach()
        {
            _occupiedCellsComponent.OnBuildingAdded -= OnBuildingAdded;
            _occupiedCellsComponent.OnBuildingRemoved -= OnBuildingRemoved;
            _waterFlowComponent.OnChanged -= OnPipeFlowChanged;
            _consumersComponent.ConsumptionChainChanged -= OnConsumptionChainChanged;
            _pipesComponent.ChainChanged -= OnChainChanged;
        }

        // PORTED_RVA: 0x5d52220
        protected override void OnDispose()
        {
            _consumersComponent = null;
            _occupiedCellsComponent = null;
            _waterFlowComponent = null;
        }
    }
}
