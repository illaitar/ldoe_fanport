// PORTED_CLASS: Assets.Core.Game.Battle.LocationViewBehavioursManager
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Battle
{
    public class LocationViewBehavioursManager
    {
        private readonly BattleController _battleController;
        private readonly LocationModelView _locationView;
        private readonly List<ILocationViewBehaviourController> _behaviours;
        private bool _inited;

        // PORTED_RVA: 0x4a3cfd4
        public LocationViewBehavioursManager(BattleController battleController)
        {
            _battleController = battleController;
            _locationView = battleController.LocationModelView;
            _behaviours = new List<ILocationViewBehaviourController>();
        }

        // PORTED_RVA: 0x4a3d088
        public void Init()
        {
            if (_inited)
            {
                return;
            }

            _inited = true;
            SimpleBehaviourViewContext context = new SimpleBehaviourViewContext(_battleController);
            foreach (string behaviourId in _locationView.ViewDescription.Behaviours)
            {
                ILocationBehaviourViewDescription description = _battleController.Manager.References.LocationViewBehaviours[behaviourId];
                ILocationViewBehaviourController controller = FactoryManager.Factory.Build<ILocationViewBehaviourController>(description.Type, description, context);
                controller.Init();
                _behaviours.Add(controller);
            }
        }

        // PORTED_RVA: 0x4a3d544
        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }

            _inited = false;
            foreach (ILocationViewBehaviourController behaviour in _behaviours)
            {
                behaviour.Dispose();
            }

            _behaviours.Clear();
        }
    }
}
