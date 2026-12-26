using System;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Extensions;
using Assets.Core.Manager.BtlConnectManager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Extensions;
using Framework.Async.Awaiter;
using Models.Unit;

namespace Assets.Core.Manager
{
    public class ApplicationPauseResolver
    {
        private enum PauseResolverStates
        {
            Default = 0,
            NonRestartingScene = 1,
        }

        private const int _pauseThresholdInSeconds = 360;
        private const long _slowPauseStepThresholdMs = 100L;
        private readonly Dictionary<PauseResolverStates, PauseResolverStateBase> _states = new Dictionary<PauseResolverStates, PauseResolverStateBase>();
        private readonly GameManager _manager;
        private PauseResolverStates _currentState;
        private double _pauseStartTs;
        private bool _isPaused;

        public event Action<bool> PauseEvent;

        public ApplicationPauseResolver(GameManager manager)
        {
            _manager = manager;
            _pauseStartTs = GetLocalTs();
            _states[PauseResolverStates.Default] = CreateState(PauseResolverStates.Default);
            _states[PauseResolverStates.NonRestartingScene] = CreateState(PauseResolverStates.NonRestartingScene);
            _currentState = PauseResolverStates.Default;
        }

        public void SetPauseStartTsOutdated()
        {
            _pauseStartTs = GetLocalTs() - (_pauseThresholdInSeconds + 1);
        }

        public async void Resolve(bool pause)
        {
            if (_isPaused == pause || _manager.PlayersManager.Self == null)
            {
                return;
            }

            _isPaused = pause;
            MeasurePauseStep("PauseConnection", pause, () => PauseConnection(pause));
            if (pause)
            {
                _pauseStartTs = GetLocalTs();
                MeasurePauseStep("SaveValidateController.GamePaused", pause, () => _manager.SaveValidateController.GamePaused(_manager.Context.SyncGameManager.UserNow.Get));
                MeasurePauseStep("ForceDisableConsumableRunning", pause, () => _manager.PlayersManager.Self.Character.ForceDisableConsumableRunning());
            }
            else
            {
                _manager.RequestManager.OnUpdateServerTs += OnUpdateServerTs;
                double pauseTsDiff = GetLocalTs() - _pauseStartTs;
                _manager.ConnectionStatistics.Unpause(pauseTsDiff);
                IActionDescription unpauseAction = _manager.Context.References.Actions["unpause_action"];
                Arguments args = new Arguments();
                args.AddDouble("pause_ts_diff", pauseTsDiff);
                args.AddEntity("player", _manager.PlayersManager.Self);
                args.AddEntity("character", _manager.PlayersManager.Self.Character);
                if (unpauseAction.Check(_manager.PlayersManager.Self, args))
                {
                    await WaitFrameIfUnpaused(pause);
                    MeasurePauseStep("unpauseAction.Make", pause, () => unpauseAction.Make(_manager.PlayersManager.Self, args));
                }

                await WaitFrameIfUnpaused(pause);
                MeasurePauseStep("PauseResolverState.Resolve", pause, () => _states[_currentState].Resolve(pauseTsDiff));
                await WaitFrameIfUnpaused(pause);
                MeasurePauseStep("SetState.Default", pause, () => SetState(PauseResolverStates.Default));
            }

            await WaitFrameIfUnpaused(pause);
            if (_isPaused != pause)
            {
                return;
            }

            MeasurePauseStep("NotificationsManager.OnApplicationPause", pause, () => _manager.Context.NotificationsManager?.OnApplicationPause(pause));
            await InvokePauseEvent(pause);
        }

        public void PauseRestartScene()
        {
            SetState(PauseResolverStates.NonRestartingScene);
        }

        private void OnUpdateServerTs(double ts)
        {
            _manager.RequestManager.OnUpdateServerTs -= OnUpdateServerTs;
            _manager.PlayersManager.Self.Character.ResetConsumableRunningState();
        }

        private static double GetLocalTs()
        {
            return DateTime.Now.TotalSeconds();
        }

        private void SetState(PauseResolverStates state)
        {
            _currentState = state;
        }

        private PauseResolverStateBase CreateState(PauseResolverStates state)
        {
            if (state == PauseResolverStates.NonRestartingScene)
            {
                return new PauseResolverNonRestartingSceneState(_pauseThresholdInSeconds, _manager);
            }

            if (state == PauseResolverStates.Default)
            {
                return new PauseResolverDefaultState(_pauseThresholdInSeconds, _manager);
            }

            return null;
        }

        private void PauseConnection(bool pause)
        {
            IBtlConnection btlConnection = _manager.RequestManager?.BtlConnection;
            if (btlConnection == null)
            {
                return;
            }

            if (pause)
            {
                btlConnection.UdpHost.Pause();
            }
            else
            {
                btlConnection.UdpHost.Unpause();
            }
        }

        private void MeasurePauseStep(string stepName, bool pause, Action action)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            action();
            stopwatch.Stop();
            if (stopwatch.ElapsedMilliseconds >= _slowPauseStepThresholdMs)
            {
                int ms = stopwatch.ElapsedMilliseconds >= int.MaxValue ? int.MaxValue : (int)stopwatch.ElapsedMilliseconds;
                _manager.AnalyticsManager.CustomTrack(true, false, "application_pause", "step", stepName, ms, pause ? "pause" : "unpause", null);
            }
        }

        private static async IAwaiter<Unit> WaitFrameIfUnpaused(bool pause)
        {
            if (!pause)
            {
                await AsyncExtensions.WaitForFrames(1);
            }

            return Unit.unit;
        }

        private async IAwaiter<Unit> InvokePauseEvent(bool pause)
        {
            if (PauseEvent == null)
            {
                return Unit.unit;
            }

            Delegate[] delegates = PauseEvent.GetInvocationList();
            for (int i = 0; i < delegates.Length; i++)
            {
                Action<bool> handler = (Action<bool>)delegates[i];
                await WaitFrameIfUnpaused(pause);
                string stepName = "PauseEvent." + handler.Method.DeclaringType?.Name + "." + handler.Method.Name;
                MeasurePauseStep(stepName, pause, () => handler(pause));
            }

            return Unit.unit;
        }
    }
}
