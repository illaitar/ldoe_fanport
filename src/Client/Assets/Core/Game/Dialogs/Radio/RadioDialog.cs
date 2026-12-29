// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Radio.RadioStates;
using Assets.Core.Models.Arguments;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Radio
{
    public class RadioDialog : DialogController
    {
        public RadioDialogContainer Container;
        private RadioDialogViewDescription _viewDescription;
        private SignalDrawer _signalDrawer;
        private float _currentMarkerSpeed;
        private float _targetMarkerPosition;
        private SimpleCancellationToken _markerTranslationCancellationToken;
        private string _currentState = "idle";
        private string _scheduledState;
        private readonly Dictionary<string, RadioState> _states = new Dictionary<string, RadioState>();

        // PORTED_RVA: 0x4ecc9d8
        public override string DialogId => "radio";

        // PORTED_RVA: 0x4ecca18
        public string CurrentSignalId => _currentState;

        // PORTED_RVA: 0x4ecca20
        public bool IsInteractionButtonActive
        {
            get
            {
                if (_currentState == "idle")
                {
                    return false;
                }

                return _states.TryGetValue(_currentState, out RadioState state) && state.IsConfirmButtonAvailable;
            }
        }

        // PORTED_RVA: 0x4eccad0
        private bool IsMarkerAtTargetPosition => Mathf.Abs(Container.RadioSlider.value - _targetMarkerPosition) < float.Epsilon;

        // PORTED_RVA: 0x4eccb1c
        protected override void OnInit()
        {
            _viewDescription = new RadioDialogViewDescription(DialogDescription.Params);
            Arguments arguments = new Arguments();
            arguments.AddEntity("player", Manager.Player);
            arguments.AddEntity("location", Manager.EntityContext.Location);
            Container.RadioSlider.onValueChanged.AddListener(OnMarkerValueChanged);
            _signalDrawer = new SignalDrawer(Container.Line);
            foreach (KeyValuePair<string, RadioStateViewDescription> pair in _viewDescription.States)
            {
                _states[pair.Key] = BuildRadioState(pair.Key, pair.Value);
                _states[pair.Key].Init(pair.Key, Manager, arguments, pair.Value, Container);
                _states[pair.Key].QuestButtonClicked += OnQuestButtonClicked;
                _states[pair.Key].CloseRequested += CloseDialog;
            }
        }

        // PORTED_RVA: 0x4ecd838
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x4ecd850
        protected override void OnShow()
        {
            Container.Root.SetActive(true);
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled)
            {
                global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.Instance.TriggerNativeRadioBroadcast();
            }
            Container.CloseButton.onClick.AddListener(CloseDialog);
            foreach (RadioState state in _states.Values)
            {
                state.Refresh();
            }

            LdoePlayerPrefs.SetInt("radio_dialog_opened", 1);
            SetState(_currentState);
            Manager.ModelView.SecondsRate.OnTick += OnSecondsTick;
        }

        // PORTED_RVA: 0x4ecdbac
        protected override void OnHide()
        {
            Manager.ModelView.SecondsRate.OnTick -= OnSecondsTick;
            Container.Root.SetActive(false);
            Container.CloseButton.onClick.RemoveListener(CloseDialog);
            ResetCurrentState();
            SetState("idle");
        }

        // PORTED_RVA: 0x4ecdda0
        private void OnSecondsTick()
        {
            foreach (RadioState state in _states.Values)
            {
                state.Refresh();
            }

            if (!string.IsNullOrEmpty(_currentState) && _currentState != "idle" && !_states[_currentState].IsAvailable)
            {
                ResetCurrentState();
                SetState("idle");
            }
        }

        // PORTED_RVA: 0x4ecdf7c
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4ecdf84
        private void Update()
        {
            if (!IsShowComplete)
            {
                return;
            }

            _signalDrawer.Draw(_currentState != "idle", Container.RadioSlider.value);
            foreach (RadioState state in _states.Values)
            {
                state.TickQuestButton();
            }

            if (!string.IsNullOrEmpty(_currentState))
            {
                _states[_currentState].Tick();
            }
        }

        // PORTED_RVA: 0x4ece368
        private void OnMarkerValueChanged(float value)
        {
            string state = IsMarkerAtTargetPosition ? _scheduledState : "idle";
            if (_currentState != state)
            {
                ResetCurrentState();
                SetState(state);
            }
        }

        // PORTED_RVA: 0x4ecdaf4
        private void SetState(string state)
        {
            _currentState = state;
            RadioState radioState = _states[_currentState];
            Container.ContentState.SetState(radioState.ContentStateName);
            radioState.Set();
        }

        // PORTED_RVA: 0x4ecdcfc
        private void ResetCurrentState()
        {
            if (!string.IsNullOrEmpty(_currentState))
            {
                _states[_currentState].Unset();
                _currentState = string.Empty;
            }
        }

        // PORTED_RVA: 0x4ece3f4
        private void OnQuestButtonClicked(string stateKey)
        {
            if (_markerTranslationCancellationToken != null)
            {
                _markerTranslationCancellationToken.Cancel();
            }

            _markerTranslationCancellationToken = new SimpleCancellationToken();
            _scheduledState = stateKey;
            TranslateMarkerAsync(_states[stateKey].MarkerPosition, _markerTranslationCancellationToken);
        }

        // PORTED_RVA: 0x4ece4e8
        private async void TranslateMarkerAsync(float targetPosition, SimpleCancellationToken cancellationToken)
        {
            _targetMarkerPosition = targetPosition;
            while (!IsMarkerAtTargetPosition)
            {
                if (cancellationToken.IsCancelled)
                {
                    return;
                }

                _currentMarkerSpeed = Mathf.Min(_currentMarkerSpeed + _viewDescription.MarkerAcceleration * Time.deltaTime, _viewDescription.MarkerMaxSpeed);
                Container.RadioSlider.value = Mathf.MoveTowards(Container.RadioSlider.value, targetPosition, _currentMarkerSpeed * Time.deltaTime);
                await Task.Yield();
            }

            _currentMarkerSpeed = 0f;
        }

        // PORTED_RVA: 0x4ecd4e0
        private static RadioState BuildRadioState(string key, RadioStateViewDescription viewDescription)
        {
            string id = string.IsNullOrEmpty(viewDescription.Type) ? key : viewDescription.Type;
            switch (id)
            {
                case "bunker_a":
                    return new BunkerARadioState();
                case "raiders":
                    return new RaidersRadioState();
                case "trader":
                    return new TraderRadioState();
                case "act_trader":
                    return new ActTraderRadioState();
                case "idle":
                    return new IdleRadioState();
                case "radio_defence":
                    return new RadioDefenceRadioState();
                default:
                    return new SimpleRadioState();
            }
        }

        // PORTED_RVA: 0x4ece5e0
        protected override void OnDispose()
        {
            Manager.ModelView.SecondsRate.OnTick -= OnSecondsTick;
            if (_markerTranslationCancellationToken != null)
            {
                _markerTranslationCancellationToken.Cancel();
            }

            Container.RadioSlider.onValueChanged.RemoveListener(OnMarkerValueChanged);
            Container.CloseButton.onClick.RemoveListener(CloseDialog);
            foreach (RadioState state in _states.Values)
            {
                state.QuestButtonClicked -= OnQuestButtonClicked;
                state.CloseRequested -= CloseDialog;
            }

            ResetCurrentState();
            foreach (RadioState state in _states.Values)
            {
                state.Dispose();
            }
        }

        // PORTED_RVA: 0x4eceb48
        public RadioDialog()
        {
        }
    }
}
