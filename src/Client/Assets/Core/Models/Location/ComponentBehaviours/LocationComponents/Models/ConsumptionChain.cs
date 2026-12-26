// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.ConsumptionChain
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Builder.Building;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public class ConsumptionChain
    {
        private readonly PipesChain _pipesChain;
        private readonly HashSet<IBuilding> _consumers = new HashSet<IBuilding>();
        private readonly HashSet<IBuilding> _producers = new HashSet<IBuilding>();
        private double _consumption;
        private double _production;

        // PORTED_RVA: 0x5d35124
        // PORTED_RVA: 0x5d351d4
        public event Action<ConsumptionChain> Changed;

        // PORTED_RVA: 0x5d35284
        public bool IsEnable => _consumption <= _production;

        // PORTED_RVA: 0x5d35294
        public string SupplyId => _pipesChain.SupplyId;

        // PORTED_RVA: 0x5d352ac
        public IEnumerable<int> Cells => _pipesChain.Cells;

        // PORTED_RVA: 0x5d35310
        public IEnumerable<IBuilding> Consumers => _consumers;

        // PORTED_RVA: 0x5d35318
        public ConsumptionChain(PipesChain pipesChain)
        {
            _pipesChain = pipesChain;
        }

        // PORTED_RVA: 0x5d353d8
        public bool TryToAddBuilding(IFurnitureBuilding building, IEnumerable<int> cells)
        {
            bool added = false;
            if (building.IsConsumer())
            {
                added = AddConsumer(building, cells);
            }
            if (building.IsProducer())
            {
                added |= AddProducer(building, cells);
            }
            if (!added)
            {
                return false;
            }
            AttachBuilding(building);
            UpdateState();
            return true;
        }

        // PORTED_RVA: 0x5d359e8
        public bool TryToRemoveBuilding(IBuilding building)
        {
            bool removed = false;
            if (building.IsConsumer())
            {
                removed = RemoveConsumer(building);
            }
            if (building.IsProducer())
            {
                removed |= RemoveProducer(building);
            }
            if (!removed)
            {
                return false;
            }
            DetachBuilding(building);
            UpdateState();
            return true;
        }

        // PORTED_RVA: 0x5d35808
        private void AttachBuilding(IFurnitureBuilding building)
        {
            if (building.BuildingCommunications.IsProducer)
            {
                building.ConsumptionsChanged += OnBuildingConsumptionsChanged;
            }
        }

        // PORTED_RVA: 0x5d35bac
        private void DetachBuilding(IBuilding building)
        {
            building.ConsumptionsChanged -= OnBuildingConsumptionsChanged;
            building.BuildingCommunications.DisableConsumersCommunication(_pipesChain.SupplyId);
        }

        // PORTED_RVA: 0x5d35d84
        private void OnBuildingConsumptionsChanged(IBuilding building)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x5d359e4
        private void UpdateProductivity()
        {
            UpdateState();
        }

        // PORTED_RVA: 0x5d35d88
        private void UpdateState()
        {
            bool wasEnable = IsEnable;
            _consumption = 0;
            foreach (IBuilding consumer in _consumers)
            {
                _consumption += consumer.BuildingCommunications.GetConsumeAmount(_pipesChain.SupplyId);
            }

            _production = 0;
            foreach (IBuilding producer in _producers)
            {
                _production += producer.BuildingCommunications.GetProduceAmount(_pipesChain.SupplyId);
            }

            _production = Math.Min(_production, _pipesChain.Throughput);
            UpdateConsumersByState(IsEnable);
            UpdateSourcesOverload();
            if (wasEnable != IsEnable)
            {
                CallChanged();
            }
        }

        // PORTED_RVA: 0x5d36234
        private void UpdateConsumersByState(bool isEnable)
        {
            if (isEnable)
            {
                EnableConsumers();
            }
            else
            {
                DisableConsumers();
            }
        }

        // PORTED_RVA: 0x5d36240
        private void UpdateSourcesOverload()
        {
            int overload = (int)(_consumption - _production);
            foreach (IBuilding producer in _producers)
            {
                producer.BuildingCommunications.SetSourceCommunicationOverload(_pipesChain.SupplyId, overload);
            }
        }

        // PORTED_RVA: 0x5d36734
        private void DisableConsumers()
        {
            foreach (IBuilding consumer in _consumers)
            {
                consumer.BuildingCommunications.DisableConsumersCommunication(_pipesChain.SupplyId);
            }
        }

        // PORTED_RVA: 0x5d364e0
        private void EnableConsumers()
        {
            foreach (IBuilding consumer in _consumers)
            {
                consumer.BuildingCommunications.EnableConsumersCommunication(_pipesChain.SupplyId);
            }
        }

        // PORTED_RVA: 0x5d35644
        private bool AddProducer(IBuilding building, IEnumerable<int> cells)
        {
            if (!_pipesChain.Contains(cells))
            {
                return false;
            }
            bool contains = _producers.Contains(building);
            if (!building.BuildingCommunications.HasProducer(_pipesChain.SupplyId) || contains)
            {
                return false;
            }
            _producers.Add(building);
            return true;
        }

        // PORTED_RVA: 0x5d35490
        private bool AddConsumer(IBuilding building, IEnumerable<int> cells)
        {
            if (!_pipesChain.Contains(cells))
            {
                return false;
            }
            if (_consumers.Contains(building))
            {
                return false;
            }
            if (!building.BuildingCommunications.HasConsumer(_pipesChain.SupplyId))
            {
                return false;
            }
            _consumers.Add(building);
            return true;
        }

        // PORTED_RVA: 0x5d35b1c
        private bool RemoveProducer(IBuilding building)
        {
            bool contains = _producers.Contains(building);
            if (contains)
            {
                _producers.Remove(building);
            }
            return contains;
        }

        // PORTED_RVA: 0x5d35a8c
        private bool RemoveConsumer(IBuilding building)
        {
            bool contains = _consumers.Contains(building);
            if (contains)
            {
                _consumers.Remove(building);
            }
            return contains;
        }

        // PORTED_RVA: 0x5d364c0
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x5d36a2c
        public void Dispose()
        {
            Changed = null;
            foreach (IBuilding consumer in _consumers)
            {
                DetachBuilding(consumer);
            }
            foreach (IBuilding producer in _producers)
            {
                DetachBuilding(producer);
            }
        }
    }
}
