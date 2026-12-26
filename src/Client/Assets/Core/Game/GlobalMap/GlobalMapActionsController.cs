// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapActionsController
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapActions;
using Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description;
using Assets.Core.Manager;

namespace Assets.Core.Game.GlobalMap
{
    public class GlobalMapActionsController
    {
        private readonly IList<IGlobalMapAction> _actions = new List<IGlobalMapAction>();

        private readonly IList<IGlobalMapAction> _actionsToRemove = new List<IGlobalMapAction>();

        private GameManager _manager;

        private GlobalMapModel _globalMap;

        private bool _inited;

        // PORTED_RVA: 0x482cedc
        public void Init(GameManager manager)
        {
            if (manager.EntityContext.GlobalMap.Description.GlobalMapActions.WorkRequirement.Check(manager.Player))
            {
                _manager = manager;
                _inited = true;
                _globalMap = manager.EntityContext.GlobalMap;
                FillActions();
            }
        }

        // PORTED_RVA: 0x482d02c
        private void FillActions()
        {
            if (_globalMap != null && _globalMap.Actions.Count > 0)
            {
                foreach (string action in _globalMap.Actions)
                {
                    TryToAddAction(action);
                }
                _globalMap.Actions.Clear();
            }
        }

        // PORTED_RVA: 0x482d1a4
        private void TryToAddAction(string actionId)
        {
            if (_globalMap.Description.GlobalMapActions.Actions.TryGetValue(actionId, out IGlobalMapActionDescription value) && value.Check(_manager.Player, null))
            {
                IGlobalMapAction globalMapAction = FactoryManager.Factory.Build<IGlobalMapAction>(value.ActionType, new object[] { _manager, value });
                _actions.Add(globalMapAction);
                globalMapAction.Init();
            }
        }

        // PORTED_RVA: 0x482d528
        public void Update(float deltaTime)
        {
            if (!_inited)
            {
                return;
            }
            FillActions();
            for (int i = 0; i < _actions.Count; i++)
            {
                IGlobalMapAction globalMapAction = _actions[i];
                globalMapAction.Update(deltaTime);
                if (globalMapAction.IsCompleted())
                {
                    _actionsToRemove.Add(globalMapAction);
                }
            }
            for (int j = 0; j < _actionsToRemove.Count; j++)
            {
                _actions.Remove(_actionsToRemove[j]);
            }
            _actionsToRemove.Clear();
        }

        // PORTED_RVA: 0x482d98c
        public void Dispose()
        {
            _inited = false;
            foreach (IGlobalMapAction action in _actions)
            {
                action.Dispose();
            }
            _actions.Clear();
            _actionsToRemove.Clear();
        }

        // PORTED_RVA: 0x482dd84
        public GlobalMapActionsController()
        {
        }
    }
}
