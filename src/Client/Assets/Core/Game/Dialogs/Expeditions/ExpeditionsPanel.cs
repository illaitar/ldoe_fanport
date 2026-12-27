// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionsPanel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionsPanel : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionsPanelContainer _container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionsDescription _description;
        private global::Models.Model.Battler.BattlerData.IBattlerModel _battlerModel;
        private global::UnityEngine.UI.Button _mercenariesButton;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionController> _expeditions;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionPointContainer> _pointContainers;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController> _selection;
        private int _currentExpeditionIndex;
        // PORTED_RVA: 0x518d60c
        public int CurrentExpeditionIndex => _currentExpeditionIndex;

        // PORTED_RVA: 0x518d614
        public void Init(
            global::Assets.Core.Manager.GameManager manager,
            global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionsDescription description,
            global::UnityEngine.UI.Button mercenariesButton)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _description = description;
            _battlerModel = _manager.Player.Context.SyncModels.UserEntities.UserEntity.BattlerModel;
            _mercenariesButton = mercenariesButton;
            global::UnityEngine.GameObject prefab = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other)
                .Get<global::UnityEngine.GameObject>("prefab_Expedition");
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionDescription expeditionDesc in _description.Expeditions)
            {
                global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionController exp =
                    global::UnityEngine.Object.Instantiate(prefab, _container.ExpeditionsRoot).GetComponent<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionController>();
                exp.Init(_manager, expeditionDesc);
                exp.Hide();
                _expeditions.Add(exp);

                global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionPointContainer point =
                    global::UnityEngine.Object.Instantiate(_container.PointGo, _container.PointsRoot).GetComponent<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionPointContainer>();
                point.SetActive(true);
                point.SetState(0);
                _pointContainers.Add(point);
            }

            _selection.Selected += OnMissionSelected;
            _container.RightButton.onClick.AddListener(OnRightButtonClick);
            _container.LeftButton.onClick.AddListener(OnLeftButtonClick);
            _container.RewardsButton.onClick.AddListener(OpenRewardMissionInfo);
        }

        // PORTED_RVA: 0x518dd98
        public void Show()
        {
            (bool isTimerActive, double timerTime) = _battlerModel.GetTimerInfo();
            int rewardsAmount = GetRewardsAmount();
            _container.SetRewardsAmount(rewardsAmount, !isTimerActive);
            _container.SetNotification(!isTimerActive && rewardsAmount > 0);
            SetExpedition(_currentExpeditionIndex);
            _container.SetExpeditionTimer(isTimerActive, timerTime);
            _container.RewardsButton.interactable = _description.TakeButtonRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            _manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
        }

        // PORTED_RVA: 0x518dffc
        private int GetRewardsAmount()
        {
            int count = 0;
            foreach (global::Models.Model.Battler.Missions.BattlerMissionDescription missionDesc in global::Models.Model.Battler.Missions.BattlerMissionDescription.Enum)
            {
                if (_manager.References.BattlerMissions.TryGetValue(missionDesc.Id, out global::Assets.Core.Models.NewMercenaries.Battler.BattlerMissionDescription clientDesc) && clientDesc.IsRegular)
                {
                    global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Models.Model.Battler.BattlerData.IBattlerMission> mission =
                        _battlerModel.Get(missionDesc.Id);
                    if (mission.IsRight && mission.AsRight.IsOnceCompleted && !mission.AsRight.IsRewardClaimed)
                    {
                        count += global::System.Linq.Enumerable.ToList(clientDesc.RegularReward.GetInfo(_manager)).Count;
                    }
                }
            }

            return count;
        }

        // PORTED_RVA: 0x518ed50
        public void Hide()
        {
            _expeditions[_currentExpeditionIndex].Hide();
            _pointContainers[_currentExpeditionIndex].SetState(0);
            _currentExpeditionIndex = 0;
            _manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
        }

        // PORTED_RVA: 0x518ee60
        private void OnSecondRateTick()
        {
            (bool isTimerActive, double timerTime) = _battlerModel.GetTimerInfo();
            _container.SetExpeditionTimer(isTimerActive, timerTime);
            int rewardsAmount = GetRewardsAmount();
            _container.SetRewardsAmount(rewardsAmount, !isTimerActive);
            _container.SetNotification(!isTimerActive && rewardsAmount > 0);
        }

        // PORTED_RVA: 0x518ef64
        private void OnRightButtonClick()
        {
            SetExpedition(_currentExpeditionIndex + 1);
        }

        // PORTED_RVA: 0x518ef70
        private void OnLeftButtonClick()
        {
            SetExpedition(_currentExpeditionIndex - 1);
        }

        // PORTED_RVA: 0x518ef7c
        private void OpenRewardMissionInfo()
        {
            _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionRewardsInfoDialog>("expedition_rewards_info").Show();
        }

        // PORTED_RVA: 0x518e9c4
        private void SetExpedition(int expedition)
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _expeditions[_currentExpeditionIndex].Hide();
            _pointContainers[_currentExpeditionIndex].SetState(0);
            int maxIndex = _expeditions.Count - 1;
            _currentExpeditionIndex = global::UnityEngine.Mathf.Clamp(expedition, 0, maxIndex);
            _container.SetInteractableLeftPanel(_currentExpeditionIndex > 0);
            _container.SetInteractableRightPanel(_currentExpeditionIndex < maxIndex);
            _expeditions[_currentExpeditionIndex].Show();
            bool isShown = _expeditions[_currentExpeditionIndex].Description.ShowRequirement.Check(_manager.Player);
            _container.SetState(isShown ? 1 : 0);
            _pointContainers[_currentExpeditionIndex].SetState(1);
            _mercenariesButton.interactable = isShown && !_expeditions[_currentExpeditionIndex].Description.IsLastMissionsCompleted(_battlerModel);
            SetMissions(_expeditions[_currentExpeditionIndex].Description);
        }

        // PORTED_RVA: 0x518f1f0
        private void SetMissions(global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionDescription description)
        {
            CleanMissions();
            if (!global::Models.Model.Battler.BattlerData.BattlerMissionSequenceDescription.Enum.TryFromId(
                description.SequenceId,
                out global::Models.Model.Battler.BattlerData.BattlerMissionSequenceDescription sequence))
            {
                return;
            }

            var missions = new global::System.Collections.Generic.List<global::Models.Model.Battler.Missions.IBattlerMissionDescription>(sequence.Missions);
            string currentMissionId = description.GetCurrentMissionId(_battlerModel);
            int minCount = global::System.Math.Min(_container.Missions.Count, missions.Count);
            if (minCount <= 0)
            {
                return;
            }

            global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController currentController = _container.Missions[0];
            int i = 0;
            for (; i < minCount; i++)
            {
                global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController ctrl = _container.Missions[i];
                ctrl.Init(_manager, _battlerModel, _selection);
                bool isCurrent = missions[i].Id == currentMissionId;
                if (isCurrent)
                {
                    currentController = ctrl;
                }

                ctrl.Show(missions[i], isCurrent, i == missions.Count - 1);
            }

            for (int j = minCount; j < _container.Missions.Count; j++)
            {
                _container.Missions[j].Init(_manager, _battlerModel, _selection);
                _container.Missions[j].Hide();
            }

            for (int j = minCount; j < missions.Count; j++)
            {
                global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController ctrl =
                    global::UnityEngine.Object.Instantiate(_container.MissionPrefab, _container.MissionsRoot).GetComponent<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController>();
                ctrl.Init(_manager, _battlerModel, _selection);
                bool isCurrent = missions[j].Id == currentMissionId;
                ctrl.Show(missions[j], isCurrent, j == missions.Count - 1);
                _container.Missions.Add(ctrl);
                if (isCurrent)
                {
                    currentController = ctrl;
                }
            }

            global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(_container.MissionsRoot);
            if (currentController != null)
            {
                ScrollToPosition(currentController.PositionX);
            }
        }

        // PORTED_RVA: 0x518f78c
        private void ScrollToPosition(float position)
        {
            float viewportWidth = _container.ScrollRect.viewport.rect.width;
            float contentWidth = _container.ScrollRect.content.rect.width;
            float x = viewportWidth * 0.5f - position;
            if (x > 0f)
            {
                x = 0f;
            }
            else
            {
                float minX = viewportWidth - contentWidth;
                if (x < minX)
                {
                    x = minX;
                }
            }

            global::UnityEngine.Vector3 localPos = _container.ScrollRect.content.localPosition;
            _container.ScrollRect.content.localPosition = new global::UnityEngine.Vector3(x, localPos.y, localPos.z);
        }

        // PORTED_RVA: 0x518f89c
        private void CleanExpeditions()
        {
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionController exp in _expeditions)
            {
                exp.Dispose();
                global::UnityEngine.Object.Destroy(exp.gameObject);
            }

            _expeditions.Clear();
        }

        // PORTED_RVA: 0x518f0b4
        private void CleanMissions()
        {
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController mission in _container.Missions)
            {
                mission.Dispose();
            }
        }

        // PORTED_RVA: 0x518fa50
        private void OnMissionSelected(
            global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController> self,
            global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController olditem,
            global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController newitem)
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _expeditions[_currentExpeditionIndex].ShowSelectedMission(newitem);
        }

        // PORTED_RVA: 0x518fae4
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _selection.Selected -= OnMissionSelected;
            _manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
            _container.RightButton.onClick.RemoveListener(OnRightButtonClick);
            _container.LeftButton.onClick.RemoveListener(OnLeftButtonClick);
            _container.RewardsButton.onClick.RemoveListener(OpenRewardMissionInfo);
            CleanMissions();
            CleanExpeditions();
        }

        // PORTED_RVA: 0x518fd44
        public ExpeditionsPanel()
        {
            _expeditions = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionController>();
            _pointContainers = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionPointContainer>();
            _selection = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionMissionController>();
        }
    }
}
