// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.GlobalMap.GlobalMapQuestTaskViewBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.GlobalMap;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager;
using Common.ReactCore;
using UnityEngine;

namespace Assets.Core.Models.QuestsNew.View.GlobalMap
{
    public sealed class GlobalMapQuestTaskViewBehaviour : BaseCoreController, IQuestTaskViewBehaviour, IController
    {
        private readonly GameManager _manager;
        private readonly ITask _task;
        private readonly ITaskViewDescription _taskDescription;
        private int _locationsRotationCounter;

        // PORTED_RVA: 0x5c72244
        public GlobalMapQuestTaskViewBehaviour(GameManager manager, ITask task, ITaskViewDescription taskDescription)
        {
            _manager = manager;
            _task = task;
            _taskDescription = taskDescription;
            _locationsRotationCounter = 0;
        }

        // PORTED_RVA: 0x5c76da0
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x5c76da4
        public bool TryFocus()
        {
            List<string> locations = _taskDescription
                .GetCheckedLocations(_manager.Player, _manager.EntityContext.Arguments)
                .Where(location => string.IsNullOrEmpty(_task.Location) || _task.Location == location)
                .ToList();

            if (locations.Count == 0)
            {
                return false;
            }

            if (_locationsRotationCounter >= locations.Count)
            {
                _locationsRotationCounter = 0;
            }

            GlobalMapLocationDescription locationDesc = _manager.Player.GlobalMapMovement.GlobalMapDescription.Locations[locations[_locationsRotationCounter]];
            Vector3 position = _manager.Player.GlobalMapMovement.MapPoints.GetV3Position(_manager.References, locationDesc);
            if (_manager.GameSceneManager.CurrentScene?.SceneController?.UiController is GlobalMapUiController uiController)
            {
                uiController.Container.MapCameraDrag.Focus(position);
                _locationsRotationCounter++;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5c77130
        protected override void OnDeactivate()
        {
        }
    }
}
