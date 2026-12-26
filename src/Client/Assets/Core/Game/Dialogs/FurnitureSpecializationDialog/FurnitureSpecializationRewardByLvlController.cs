// PORTED_CLASS: Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationRewardByLvlController
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Rooms;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.FurnitureSpecializationDialog
{
    public class FurnitureSpecializationRewardByLvlController : ControllerBase
    {
        [SerializeField]
        private FurnitureSpecializationRewardByLvlContainer _container;
        private GameManager _gameManager;
        private IRoom _room;

        // PORTED_RVA: 0x5177c58
        public void Init(GameManager gameManager, FurnitureSpecializationDescription description, IRoom room, int level)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _gameManager = gameManager;
            _room = room;
            _container.SetLevelText(string.Format(LocalizationManager.GetTranslation(description.LevelTerm), level + 1));
            int currentLevel = _room.GetRoomInfo().Item2;
            SetState(level, currentLevel);
            SetCurrentState(level, currentLevel);
            SetProgress(description.Conditions[level]);
            SetRewards(description.Rewards[level]);
        }

        // PORTED_RVA: 0x517abf8
        private void SetState(int level, int currentLevel)
        {
            int state = level < currentLevel ? 2 : 0;
            if (level == currentLevel)
            {
                state = 1;
            }
            _container.SetState(state);
        }

        // PORTED_RVA: 0x517ac30
        private void SetCurrentState(int level, int currentLevel)
        {
            _container.SetCurrentState(level == currentLevel);
        }

        // PORTED_RVA: 0x517ac60
        private void SetProgress(IList<FurnitureSpecializationConditionDescription> conditions)
        {
            Arguments args = new Arguments(_gameManager.EntityContext.Arguments);
            args.AddObject("room", _room);
            int totalCurrent = 0;
            int totalMax = 0;
            foreach (FurnitureSpecializationConditionDescription condition in conditions)
            {
                int max = (int)condition.MaxAmount.Generate(_gameManager.Player, args);
                int current = (int)condition.CurrentAmount.Generate(_gameManager.Player, args);
                totalMax += max;
                totalCurrent += current < 0 ? 0 : Math.Min(current, max);
            }
            _container.SetProgressText(string.Format("{0}/{1}", totalCurrent, totalMax));
        }

        // PORTED_RVA: 0x517b19c
        private void SetRewards(IList<FurnitureSpecializationRewardDescription> rewards)
        {
            int i = 0;
            for (; i < rewards.Count; i++)
            {
                _container.Rewards[i].Init(_gameManager);
                _container.Rewards[i].Show(rewards[i]);
            }
            for (; i < _container.Rewards.Count; i++)
            {
                _container.Rewards[i].Init(_gameManager);
                _container.Rewards[i].Hide();
            }
        }

        // PORTED_RVA: 0x517b530
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            foreach (FurnitureSpecializationRewardController reward in _container.Rewards)
            {
                reward.Dispose();
            }
        }

        // PORTED_RVA: 0x517b680
        public FurnitureSpecializationRewardByLvlController()
        {
        }
    }
}
