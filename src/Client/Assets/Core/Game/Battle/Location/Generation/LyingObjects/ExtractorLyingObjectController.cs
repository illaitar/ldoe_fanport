// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.ExtractorLyingObjectController
using System;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Extractor;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects
{
    public class ExtractorLyingObjectController : LyingObjectController
    {
        private const string HealthComponentKey = "extractor_health";
        private const string HealthThresholNotifyComponentKey = "extractor_health_threshold_notify";
        private const string CountdownComponentKey = "work_time";
        private const string ExtractingStateComponentKey = "extracting_state";
        private const string ExtractingDifficultyComponentKey = "extracting_difficulty";
        private const string InterruptProducerEventId = "extraction_interrupted";
        private const string CompleteProducerEventId = "extraction_completed";
        private const string EasyExtractorUpgradeResourceId = "first_extractor_upgrade_resource";
        private const string MediumExtractorUpgradeResourceId = "medium_extractor_upgrade_resource";
        private const string HardExtractorUpgradeResourceId = "hard_extractor_upgrade_resource";
        private const string ExtractorAlarmSpeechTerm = "player_extractor_alarm_speech";
        private const string StartCountComponentKey = "start_count";
        private const sbyte StateIdle = 0;
        private const sbyte StateWorking = 1;
        private const sbyte StateReward = 2;
        private const sbyte StateBroken = 3;

        private ObjectHealthComponentDescription _healthComponent;
        private LocationIntObjectComponentDescription _healthThresholdNotifyComponent;
        private LocationIntObjectComponentDescription _workTimeComponent;
        private LocationSbyteObjectComponentDescription _extractingStateComponent;
        private LocationSbyteObjectComponentDescription _extractingDifficultyComponent;
        private LocationIntObjectComponentDescription _startCountComponent;
        private DataItem<sbyte> _stateResource;
        private DataItem<int> _healthResource;
        private int _remainingWorkTime;
        private string _analyticsLocationId;
        private readonly ExtractorContainer _extractorContainer;
        private int _healthThresholdStep;
        private ISoundUnit _workSound;
        private string _locationId;
        private string _poiId;

        // PORTED_RVA: 0x4ae3d54
        public ExtractorLyingObjectController(LyingObjectContainer container, LyingObjectModel locationObject, BattleContext context, IViewContext viewContext)
            : base(container, locationObject, context, viewContext)
        {
            _extractorContainer = (ExtractorContainer)_container;
        }

        // PORTED_RVA: 0x4ae3f00
        protected override void OnInit()
        {
            base.OnInit();
            Transform followTargetTransform = _extractorContainer.GetFollowTargetTransform();
            if (followTargetTransform != null)
            {
                _locationObjectModel.SetProperty("follow_target_transform", new NonSerializableProperty<Transform>(followTargetTransform));
            }

            if (_extractorContainer.RewardUsePoint != null)
            {
                _extractorContainer.RewardUsePoint.Init(_context, _locationObjectModel);
            }

            _healthComponent = _locationObjectModel.Description.Components.Get<ObjectHealthComponentDescription>(HealthComponentKey);
            _healthResource = _healthComponent.GetLocationResource(_context.LocationModel, _locationObjectModel);
            _workTimeComponent = _locationObjectModel.Description.Components.Get<LocationIntObjectComponentDescription>(CountdownComponentKey);
            _healthThresholdNotifyComponent = _locationObjectModel.Description.Components.Get<LocationIntObjectComponentDescription>(HealthThresholNotifyComponentKey);
            _extractingStateComponent = _locationObjectModel.Description.Components.Get<LocationSbyteObjectComponentDescription>(ExtractingStateComponentKey);
            _extractingDifficultyComponent = _locationObjectModel.Description.Components.Get<LocationSbyteObjectComponentDescription>(ExtractingDifficultyComponentKey);
            _startCountComponent = _locationObjectModel.Description.Components.Get<LocationIntObjectComponentDescription>(StartCountComponentKey);
            _stateResource = _extractingStateComponent.GetLocationResource(_context.LocationModel, _locationObjectModel);
            _healthThresholdStep = _healthThresholdNotifyComponent.Amount;
            _analyticsLocationId = _context.LocationsManager.GetCurrentLocationId();
            _locationId = _context.LocationsManager.GetCurrentLocationId();
            _poiId = GetInterestPointId();

            if (_extractingStateComponent.GetAmount(_context.LocationModel, _locationObjectModel) == StateWorking)
            {
                SendExtractorsTrack("fail_work", GetProgressPercent());
                SendFailWorkTrack();
                _workTimeComponent.SetAmount(_context.LocationModel, _locationObjectModel, 0);
                _extractingStateComponent.SetAmount(_context.LocationModel, _locationObjectModel, StateIdle);
            }

            UpdateExtractor(_extractingStateComponent.GetAmount(_context.LocationModel, _locationObjectModel));
            _healthResource.OnChange += OnHealthResourceChanged;
            _stateResource.OnChange += OnStateResourceChanged;
            _context.ManagerModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _context.Player.Character.Died += OnCharacterDied;
        }

        // PORTED_RVA: 0x4ae5114
        private void OnCharacterDied(CharacterModel character)
        {
            if (_extractingStateComponent.GetAmount(_context.LocationModel, _locationObjectModel) != StateWorking)
            {
                return;
            }

            SendExtractorsTrack("fail_work", GetProgressPercent());
            SendFailWorkTrack();
            _extractingStateComponent.SetAmount(_context.LocationModel, _locationObjectModel, StateIdle);
            _context.ManagerModelView.GameEventsManager.TriggerEvent(InterruptProducerEventId);
        }

        // PORTED_RVA: 0x4ae5230
        private void OnHealthResourceChanged(int oldValue, int newValue)
        {
            int maxValue = _healthComponent.Amount;
            if (maxValue > 0)
            {
                for (int pct = 100 - _healthThresholdStep; pct > 0; pct -= _healthThresholdStep)
                {
                    int threshold = pct * maxValue / 100;
                    if (oldValue > threshold && newValue <= threshold)
                    {
                        OnHealthThresholdCrossed();
                    }
                }
            }

            if (oldValue <= 0 && newValue > 0 && _extractingStateComponent.GetAmount(_context.LocationModel, _locationObjectModel) == StateBroken)
            {
                _extractingStateComponent.SetAmount(_context.LocationModel, _locationObjectModel, StateIdle);
            }

            if (newValue <= 0)
            {
                SendExtractorsTrack("break", GetProgressPercent());
                _extractingStateComponent.SetAmount(_context.LocationModel, _locationObjectModel, StateIdle);
            }
        }

        // PORTED_RVA: 0x4ae542c
        private void OnHealthThresholdCrossed()
        {
            if (_viewContext.SceneController is BattleController battleController)
            {
                Transform target = battleController.Characters[_context.Player.Character].CharacterContainer.Transfrom;
                battleController.BattleUiController.Container.SpeechController.ShowSpeech(
                    target,
                    NotifyHudType.Bad,
                    NotifyHudPriority.Great,
                    ExtractorAlarmSpeechTerm,
                    4f,
                    2f);
            }
        }

        // PORTED_RVA: 0x4ae5608
        private void OnStateResourceChanged(sbyte oldValue, sbyte newValue)
        {
            if (newValue == StateReward)
            {
                SendExtractorsTrack("finish_work", GetSelectedDifficulty());
            }
            else if (newValue == StateWorking)
            {
                _remainingWorkTime = _workTimeComponent.Amount;
                _healthComponent.SetAmount(_context.LocationModel, _locationObjectModel, _healthComponent.Amount);
                _extractorContainer.UpdateDragBoxByDifficulty(_extractingDifficultyComponent.GetAmount(_context.LocationModel, _locationObjectModel));
                SendExtractorsTrack("start_work", GetSelectedDifficulty());
            }

            UpdateExtractor(newValue);
        }

        // PORTED_RVA: 0x4ae5028
        private void UpdateExtractor(sbyte stateValue)
        {
            _extractorContainer.SetHpBarVisible(stateValue == StateWorking);
            _extractorContainer.UpdateProgressState(stateValue == StateReward ? 1f : 0f);
            _extractorContainer.ExtractorState.State = GetVisualState(stateValue);
            UpdateUsePoints(stateValue);
            StopWorkSound();
            if (stateValue == StateWorking)
            {
                PlayWorkSound();
            }
            else if (stateValue == StateReward)
            {
                PlayRewardSound();
            }
        }

        // PORTED_RVA: 0x4ae57b0
        private sbyte GetVisualState(sbyte stateValue)
        {
            if (stateValue == StateIdle && _extractorContainer.UseBrokenVisualOnPendingStart)
            {
                return _startCountComponent.GetAmount(_context.LocationModel, _locationObjectModel) > 0 ? StateBroken : StateIdle;
            }

            return stateValue;
        }

        // PORTED_RVA: 0x4ae59f0
        private void PlayRewardSound()
        {
            _viewContext.SoundManager.PlaySound("sounds_extractor_atv_reward", _extractorContainer.RewardUsePoint.transform);
        }

        // PORTED_RVA: 0x4ae5b50
        protected virtual void PlayWorkSound()
        {
            _workSound = _viewContext.SoundManager.PlaySound("sounds_extractor_atv_work", Container.GetTransform());
        }

        // PORTED_RVA: 0x4ae5938
        private void StopWorkSound()
        {
            if (_workSound != null)
            {
                _workSound.Stop();
                _workSound = null;
            }
        }

        // PORTED_RVA: 0x4ae5848
        private void UpdateUsePoints(sbyte stateValue)
        {
            if (_extractorContainer.RewardUsePoint != null)
            {
                _extractorContainer.RewardUsePoint.SetActive(stateValue == StateReward);
            }

            if (LyingContainer.UseController != null)
            {
                LyingContainer.UseController.UseCollider.enabled = stateValue != StateReward;
                if (stateValue != StateReward)
                {
                    LyingContainer.UseController.RestoreUsePoint();
                }
            }
        }

        // PORTED_RVA: 0x4ae5d38
        private void OnSecondsRateTick()
        {
            if (_remainingWorkTime <= 0 || _extractingStateComponent.GetAmount(_context.LocationModel, _locationObjectModel) != StateWorking)
            {
                return;
            }

            _remainingWorkTime--;
            _extractorContainer.UpdateProgressState((float)(_workTimeComponent.Amount - _remainingWorkTime) / _workTimeComponent.Amount);
            if (_remainingWorkTime <= 0)
            {
                _extractingStateComponent.SetAmount(_context.LocationModel, _locationObjectModel, StateReward);
                _context.ManagerModelView.GameEventsManager.TriggerEvent(CompleteProducerEventId);
            }
        }

        // PORTED_RVA: 0x4ae5e7c
        protected override void OnDispose()
        {
            base.OnDispose();
            _healthResource.OnChange -= OnHealthResourceChanged;
            _stateResource.OnChange -= OnStateResourceChanged;
            _context.ManagerModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            _context.Player.Character.Died -= OnCharacterDied;
            _extractorContainer.RewardUsePoint?.Dispose();
            StopWorkSound();
        }

        // PORTED_RVA: 0x4ae4fb8
        private void SendFailWorkTrack()
        {
            _context.AnalyticsManager.SendSwampRegionExtractorsFailTrack(
                _analyticsLocationId,
                GetExtractorId(),
                GetInterestPointId(),
                GetProgressPercent());
        }

        // PORTED_RVA: 0x4ae4ec4
        private void SendExtractorsTrack(string label, int value)
        {
            ExtractorLocationObjectDescription description = (ExtractorLocationObjectDescription)_locationObjectModel.Description;
            _context.AnalyticsManager.SendExtractorsTrack(
                label,
                GetExtractorId(),
                _poiId,
                value,
                GetExtractorLevel(),
                _locationId,
                description.AnalyticsCategory);
        }

        // PORTED_RVA: 0x4ae63c8
        private string GetExtractorId()
        {
            return _locationObjectModel.LocationObjectId;
        }

        // PORTED_RVA: 0x4ae4d24
        private string GetInterestPointId()
        {
            return _context.AnalyticsManager.GetPointOfInterestId(_locationObjectModel);
        }

        // PORTED_RVA: 0x4ae5744
        private int GetSelectedDifficulty()
        {
            return _extractingDifficultyComponent.GetAmount(_context.LocationModel, _locationObjectModel) + 1;
        }

        // PORTED_RVA: 0x4ae4d50
        private int GetProgressPercent()
        {
            int maxValue = _workTimeComponent.Amount;
            if (maxValue <= 0)
            {
                return 0;
            }

            int elapsed = Math.Max(0, Math.Min(maxValue, maxValue - _remainingWorkTime));
            return Math.Min(100, (int)Math.Round(elapsed * 100.0 / maxValue));
        }

        // PORTED_RVA: 0x4ae63e0
        private int GetExtractorLevel()
        {
            string upgradeResourceId = GetUpgradeResourceId();
            if (string.IsNullOrEmpty(upgradeResourceId) || !_context.Player.Resources.ContainsKey(upgradeResourceId))
            {
                return GetSelectedDifficulty();
            }

            return (int)_context.Player.Resources.Get<IResource>(upgradeResourceId).GetAmount() + 1;
        }

        // PORTED_RVA: 0x4ae65f8
        private string GetUpgradeResourceId()
        {
            switch (_locationObjectModel.LocationObjectId)
            {
                case "swamp_atv_easy_extractor":
                    return EasyExtractorUpgradeResourceId;
                case "swamp_atv_medium_extractor":
                    return MediumExtractorUpgradeResourceId;
                case "swamp_atv_hard_extractor":
                    return HardExtractorUpgradeResourceId;
                default:
                    return string.Empty;
            }
        }
    }
}
