// PORTED_CLASS: Assets.Core.Game.Battle.LocationBehavioursManager
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;

namespace Assets.Core.Game.Battle
{
    public class LocationBehavioursManager
    {
        private readonly BattleController _battleController;
        private bool _initBehavioursCreated;

        // PORTED_RVA: 0x4a36b7c
        public List<ILocationBehaviourController> LocationBehaviourControllers { get; }

        // PORTED_RVA: 0x4a36b84
        public LocationBehavioursManager(BattleController battleController)
        {
            _battleController = battleController;
            LocationBehaviourControllers = new List<ILocationBehaviourController>();
        }

        // PORTED_RVA: 0x4a36c20
        public void CreateBehaviours()
        {
            if (_initBehavioursCreated)
            {
                return;
            }

            _initBehavioursCreated = true;
            CreateLocationBehaviourControllers(_battleController.Location.Description.Behaviours);
        }

        // PORTED_RVA: 0x4a36c64
        private void CreateLocationBehaviourControllers(List<string> behavioursList)
        {
            SimpleBehaviourContext context = new SimpleBehaviourContext(_battleController);
            foreach (string behaviourId in behavioursList)
            {
                ILocationBehaviourDescription description = _battleController.Manager.References.LocationBehaviours[behaviourId];
                ILocationBehaviourController controller = FactoryManager.Factory.Build<ILocationBehaviourController>(description.Type, description, context);
                controller.Init();
                LocationBehaviourControllers.Add(controller);
            }
        }

        // PORTED_RVA: 0x4a370e8
        public void Update()
        {
            for (int i = 0; i < LocationBehaviourControllers.Count; i++)
            {
                LocationBehaviourControllers[i].Update();
            }
        }

        // PORTED_RVA: 0x4a371e8
        public void Dispose()
        {
            foreach (ILocationBehaviourController controller in LocationBehaviourControllers)
            {
                controller.Dispose();
            }

            LocationBehaviourControllers.Clear();
            _initBehavioursCreated = false;
        }
    }
}
