// PORTED_CLASS: LdoeClient.Models.Battle.NavGridObstacleObserver
using System.Collections.Generic;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Battle.ObstacleEntityObserver;
using LdoeClient.Models.Builder;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models.Battle
{
    public class NavGridObstacleObserver : IListener
    {
        private readonly INavGridModel _navGridModel;
        private readonly IEntitiesModel _entitiesModel;
        private readonly IBuilderGridModel _builderGridModel;
        private readonly Dictionary<string, IObstacleEntityObserver> _observers = new Dictionary<string, IObstacleEntityObserver>();

        // PORTED_RVA: 0x8a14400
        public NavGridObstacleObserver(
            INavGridModel navGridModel,
            IEntitiesModel entitiesModel,
            IBuilderGridModel builderGridModel)
        {
            _navGridModel = navGridModel;
            _entitiesModel = entitiesModel;
            _builderGridModel = builderGridModel;
        }

        // PORTED_RVA: 0x8a144cc
        public void Init()
        {
            foreach (IBattleEntityContainer container in _entitiesModel.Containers)
            {
                AddObserver(container);
            }
        }

        // PORTED_RVA: 0x8a14a40
        private void OnServerAdded(IBattleEntityContainer container, bool isFirstUpdate)
        {
            AddObserver(container);
        }

        // PORTED_RVA: 0x8a14a44
        private void OnServerRemoved(IBattleEntityContainer container, bool instance)
        {
            RemoveObserver(container);
        }

        // PORTED_RVA: 0x8a147e4
        private void AddObserver(IBattleEntityContainer container)
        {
            IObstacleEntityObserver observer = ObstacleEntityObserverFactory(container.Server<IBattleEntityModel>());
            if (observer != null)
            {
                observer.AddListener();
                observer.Init();
                _observers.Add(container.Id, observer);
            }
        }

        // PORTED_RVA: 0x8a14a48
        private void RemoveObserver(IBattleEntityContainer container)
        {
            if (_observers.TryGetValue(container.Id, out IObstacleEntityObserver observer))
            {
                observer.RemoveListener();
                observer.Dispose();
                _observers.Remove(container.Id);
            }
        }

        // PORTED_RVA: 0x8a14db4
        private void OnContainerAdded(IBattleEntityContainer container)
        {
            container.ServerAdded += OnServerAdded;
            container.ServerRemoved += OnServerRemoved;
            AddObserver(container);
        }

        // PORTED_RVA: 0x8a14f5c
        private void OnContainerRemoved(IBattleEntityContainer container)
        {
            RemoveObserver(container);
            container.ServerAdded -= OnServerAdded;
            container.ServerRemoved -= OnServerRemoved;
        }

        // PORTED_RVA: 0x8a14ca8
        private IObstacleEntityObserver ObstacleEntityObserverFactory(IBattleEntityModel model)
        {
            if (model is INavGridObstacleEntityModel obstacleEntityModel)
            {
                return new NavGridObstacleEntityObserver(_navGridModel, obstacleEntityModel);
            }

            if (model is IFurnitureEntityModel furnitureEntityModel && _builderGridModel != null)
            {
                return new BuilderObstacleEntityObserver(_navGridModel, furnitureEntityModel, _builderGridModel);
            }

            return null;
        }

        // PORTED_RVA: 0x8a15108
        public void AddListener()
        {
            _entitiesModel.ContainerAdded += OnContainerAdded;
            _entitiesModel.ContainerRemoved += OnContainerRemoved;
        }

        // PORTED_RVA: 0x8a15298
        public void RemoveListener()
        {
            _entitiesModel.ContainerAdded -= OnContainerAdded;
            _entitiesModel.ContainerRemoved -= OnContainerRemoved;
        }

        // PORTED_RVA: 0x8a1542c
        public void Dispose()
        {
            foreach (IObstacleEntityObserver observer in _observers.Values)
            {
                observer.RemoveListener();
            }

            _observers.Clear();
        }
    }
}
