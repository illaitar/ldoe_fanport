// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectProcessingController
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects
{
    public class LyingObjectProcessingController : LyingObjectController
    {
        private const string ProcessingStateComponentKey = "processing_state";
        private const string WorkTimeComponentKey = "work_time";
        private const string CompleteProducerEventId = "farm_saw_process_completed";
        private const sbyte StatePreWork = 1;
        private const sbyte StateWork = 2;
        private const sbyte StateReward = 3;

        private LocationSbyteObjectComponentDescription _processingStateComponent;
        private LocationIntObjectComponentDescription _workTimeComponent;
        private DataItem<sbyte> _stateResource;
        private int _remainingWorkTime;
        private readonly LyingObjectProcessingContainer _lyingObjectContainer;
        private ISoundUnit _startSound;
        private ISoundUnit _loopSound;
        private Coroutine _loopSoundCoroutine;
        private ProcessingLocationObjectDescription _processingLocationObjectDescription;

        // PORTED_RVA: 0x4ae6bc8
        public LyingObjectProcessingController(
            LyingObjectContainer container,
            LyingObjectModel locationObject,
            BattleContext context,
            IViewContext viewContext)
            : base(container, locationObject, context, viewContext)
        {
            _lyingObjectContainer = (LyingObjectProcessingContainer)container;
        }

        // PORTED_RVA: 0x4ae6cac
        protected override void OnInit()
        {
            base.OnInit();
            _processingLocationObjectDescription = (ProcessingLocationObjectDescription)_locationObjectModel.Description;
            _processingStateComponent = _locationObjectModel.Description.Components.Get<LocationSbyteObjectComponentDescription>(ProcessingStateComponentKey);
            _workTimeComponent = _locationObjectModel.Description.Components.Get<LocationIntObjectComponentDescription>(WorkTimeComponentKey);
            _stateResource = _processingStateComponent.GetLocationResource(_context.LocationModel, _locationObjectModel);
            if (_processingStateComponent.GetAmount(_context.LocationModel, _locationObjectModel) == StateWork)
            {
                _processingStateComponent.SetAmount(_context.LocationModel, _locationObjectModel, StatePreWork);
            }

            UpdateVisualState(_processingStateComponent.GetAmount(_context.LocationModel, _locationObjectModel));
            _stateResource.OnChange += OnStateResourceChanged;
            _context.ManagerModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _context.Player.Character.Died += OnCharacterDied;
        }

        // PORTED_RVA: 0x4ae70c4
        protected override void OnDispose()
        {
            _stateResource.OnChange -= OnStateResourceChanged;
            _context.ManagerModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            _context.Player.Character.Died -= OnCharacterDied;
            StopSound();
            base.OnDispose();
        }

        // PORTED_RVA: 0x4ae73a8
        private void OnStateResourceChanged(sbyte oldValue, sbyte newValue)
        {
            if (newValue == StateReward)
            {
                _context.ManagerModelView.GameEventsManager.TriggerEvent(CompleteProducerEventId);
                SendRewardAnalytics();
            }
            else if (newValue == StateWork)
            {
                _remainingWorkTime = _workTimeComponent.Amount;
                SendAnalytics("start", oldValue != StatePreWork ? 1 : 0);
            }

            UpdateVisualState(newValue);
        }

        // PORTED_RVA: 0x4ae7518
        private void SendRewardAnalytics()
        {
            SendAnalytics("end", 0);
            if (string.IsNullOrEmpty(_processingLocationObjectDescription.OutputInventoryId))
            {
                return;
            }

            IInventories inventories = _context.Player.PlayerInventories.Get(_processingLocationObjectDescription.OutputInventoryId);
            foreach (IInventoryStack stack in inventories.Stacks)
            {
                Dictionary<string, object> fields = new Dictionary<string, object>
                {
                    { "sublabel_2", stack.Id }
                };
                SendAnalytics("craft", stack.GetAmount(), _processingLocationObjectDescription.AnalyticsWorkbenchId, fields);
            }
        }

        // PORTED_RVA: 0x4ae7a78
        private void OnSecondsRateTick()
        {
            if (_remainingWorkTime < 1)
            {
                return;
            }

            if (_processingStateComponent.GetAmount(_context.LocationModel, _locationObjectModel) != StateWork)
            {
                return;
            }

            _remainingWorkTime--;
            if (_remainingWorkTime < 1)
            {
                _processingStateComponent.GetLocationResource(_context.LocationModel, _locationObjectModel).SetValue(StateReward);
            }
        }

        // PORTED_RVA: 0x4ae74ac
        private void SendAnalytics(string label, int value, string sublabel = "", Dictionary<string, object> additionalFields = null)
        {
            _context.AnalyticsManager.CustomTrack(
                true,
                true,
                _processingLocationObjectDescription.AnalyticsCategory,
                _processingLocationObjectDescription.AnalyticsAction,
                label ?? string.Empty,
                value,
                sublabel,
                additionalFields);
        }

        // PORTED_RVA: 0x4ae7060
        private void UpdateVisualState(sbyte stateValue)
        {
            _lyingObjectContainer.ProcessingStateEvent.State = stateValue;
            StopSound();
            if (stateValue == StateWork)
            {
                StartSound();
            }
        }

        // PORTED_RVA: 0x4ae7b48
        private void StartSound()
        {
            _startSound = _viewContext.SoundManager.PlaySound(_processingLocationObjectDescription.StartSound, _lyingObjectContainer.RootTransform);
            _loopSoundCoroutine = _lyingObjectContainer.StartCoroutine(LoopSoundDelay());
        }

        // PORTED_RVA: 0x4ae7cd4
        private IEnumerator LoopSoundDelay()
        {
            float delay = _startSound != null ? (float)(_startSound.Length * 0.9f) : 0.9f;
            yield return new WaitForSeconds(delay);
            _loopSound = _viewContext.SoundManager.PlaySound(_processingLocationObjectDescription.LoopSound, _lyingObjectContainer.RootTransform);
        }

        // PORTED_RVA: 0x4ae7250
        private void StopSound()
        {
            if (_loopSoundCoroutine != null)
            {
                _lyingObjectContainer.StopCoroutine(_loopSoundCoroutine);
                _loopSoundCoroutine = null;
            }

            if (_loopSound != null)
            {
                _loopSound.Stop();
            }
            _loopSound = null;

            if (_startSound != null)
            {
                _startSound.Stop();
            }
            _startSound = null;
        }

        // PORTED_RVA: 0x4ae7d68
        private void OnCharacterDied(CharacterModel character)
        {
            if (_processingStateComponent.GetAmount(_context.LocationModel, _locationObjectModel) == StateWork)
            {
                _processingStateComponent.GetLocationResource(_context.LocationModel, _locationObjectModel).SetValue(StatePreWork);
            }
        }
    }
}
