// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours.StatesBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Entity;
using Assets.Core.Models.States;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours
{
    public abstract class StatesBehaviour : IStatesBehaviour, IDisposable
    {
        public readonly struct ConfigInfo
        {
            public readonly bool SoftLockEnabled;
            public readonly bool TrappedEnabled;
            public readonly double ZoomOutApplyDelay;
            public readonly double FootApplyDuration;
            public readonly double RevertDelay;

            // PORTED_RVA: 0x45d4a0c
            public ConfigInfo(bool? softLockEnabled = default, double? zoomOutApplyDelay = default, double? footApplyDuration = default, double? revertDelay = default, bool? trappedEnabled = default)
            {
                SoftLockEnabled = softLockEnabled ?? false;
                TrappedEnabled = trappedEnabled ?? false;
                ZoomOutApplyDelay = zoomOutApplyDelay ?? 0.1;
                FootApplyDuration = footApplyDuration ?? 1.0;
                RevertDelay = revertDelay ?? 3.0;
            }
        }

        private readonly CameraModelView _cameraModelView;
        protected readonly IStates _states;
        protected readonly SimpleCancellationToken _cancellationToken;
        private readonly string _typeName;
        private readonly IDebugLogger _logger;
        private ValueTuple<bool, string[]> _capturedStates;

        public virtual IAwaiter<bool> HasResponse
        {
            // PORTED_RVA: 0x45d4478
            get;
        } = CompletedAwaiter.Of(true);

        public abstract bool IsActual { get; }

        protected ConfigInfo Config
        {
            // PORTED_RVA: 0x45d4480
            get;
        }

        protected bool HasCapturedStates
        {
            // PORTED_RVA: 0x45d3c64
            get => _capturedStates.Item1;
        }

        // PORTED_RVA: 0x45d2eb0
        protected StatesBehaviour(EntityContext context, IStates states, ConfigInfo config)
        {
            _cameraModelView = context.ModelView.CameraModelView;
            _states = states;
            Config = config;
            _cancellationToken = new SimpleCancellationToken();
            _typeName = GetType().Name;
        }

        protected abstract string[] CreateCapturedStates();

        public abstract IAwaiter<Unit> Apply();

        // PORTED_RVA: 0x45d3160
        protected void ApplyStates()
        {
            _capturedStates = (true, _capturedStates.Item2 ?? CreateCapturedStates());
            ChangeStates(_capturedStates.Item2, true);
        }

        // PORTED_RVA: 0x45d2c50
        public async IAwaiter<Unit> Revert()
        {
            await AsyncExtensions.WaitForDelay(TimeSpan.FromSeconds(Config.RevertDelay)).WithCancellationToken(_cancellationToken);
            if ((await AsyncExtensions.WaitForConditionAsync(() => !_cameraModelView.NeedSmoothDistanceReductionToTarget).WithCancellationToken(_cancellationToken)).IsRight)
            {
                RevertStates();
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x45d49a8
        private void RevertStates()
        {
            if (!_capturedStates.Item1)
            {
                return;
            }

            ChangeStates(_capturedStates.Item2, false);
            _capturedStates = (false, null);
        }

        // PORTED_RVA: 0x45d1bf8
        public void Dispose()
        {
            _cancellationToken?.Cancel();
            if (HasCapturedStates)
            {
                RevertStates();
            }
        }

        // PORTED_RVA: 0x45d4490
        private void ChangeStates(string[] modifiedStates, bool forwardChange)
        {
            IEnumerable<string> states = modifiedStates;
            if (Config.SoftLockEnabled)
            {
                states = states.Append("soft_lock");
            }

            if (Config.TrappedEnabled)
            {
                states = states.Append("trapped");
            }

            foreach (string state in states)
            {
                if (forwardChange)
                {
                    _states.Activate(state);
                }
                else
                {
                    _states.Deactivate(state);
                }
            }

            if (forwardChange)
            {
                _states.Deactivate("default");
            }
            else
            {
                _states.Activate("default");
            }
        }
    }
}
