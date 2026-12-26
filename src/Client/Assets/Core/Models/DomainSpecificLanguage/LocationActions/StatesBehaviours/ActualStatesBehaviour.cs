// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours.ActualStatesBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.States;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours
{
    public sealed class ActualStatesBehaviour : IStatesBehaviour, IDisposable
    {
        private readonly CharacterModel _character;
        private readonly StatesBehaviour.ConfigInfo _config;
        private StatesBehaviour _lastStatesBehaviour;

        public IAwaiter<bool> HasResponse
        {
            // PORTED_RVA: 0x45d0554
            get => HasResponseAsync();
        }

        public bool IsActual
        {
            // PORTED_RVA: 0x45d0620
            get => true;
        }

        // PORTED_RVA: 0x45d0628
        public ActualStatesBehaviour(CharacterModel character, StatesBehaviour.ConfigInfo? config = default)
        {
            _character = character;
            _config = config.GetValueOrDefault();
        }

        // PORTED_RVA: 0x45d069c
        private StatesBehaviour CreateStatesBehaviour()
        {
            IStates states = _character.States;
            if (states["get_off_transport"].Activated)
            {
                return new GetOffTransportStatesBehaviour(_character.Context, states, _config);
            }

            if (states["drive"].Activated)
            {
                return new TransportStatesBehaviour(_character.Context, states, _config);
            }

            if (states["drag_box"].Activated)
            {
                return new DragBoxStatesBehaviour(_character.Context, states, _config);
            }

            if (states["zoom_out"].Activated)
            {
                return new ZoomOutFootStatesBehaviour(_character.Context, states, _config);
            }

            return new FootStatesBehaviour(_character.Context, states, _config);
        }

        // PORTED_RVA: 0x45d0d60
        public async IAwaiter<Unit> Apply()
        {
            StatesBehaviour current = await GetCurrentStatesBehaviour();
            await current.Apply();
            return Unit.unit;
        }

        // PORTED_RVA: 0x45d0e28
        public async IAwaiter<Unit> Revert()
        {
            StatesBehaviour current = await GetCurrentStatesBehaviour();
            await current.Revert();
            return Unit.unit;
        }

        // PORTED_RVA: 0x45d0ef0
        public async void Dispose()
        {
            StatesBehaviour current = await GetCurrentStatesBehaviour();
            current.Dispose();
        }

        // PORTED_RVA: 0x45d0558
        private async IAwaiter<bool> HasResponseAsync()
        {
            StatesBehaviour current = await GetCurrentStatesBehaviour();
            return await current.HasResponse;
        }

        // PORTED_RVA: 0x45d0f98
        private async IAwaiter<StatesBehaviour> GetCurrentStatesBehaviour()
        {
            bool AllContinuousActionsFinished() =>
                !_character.States["using"].Activated && !_character.States["rolling"].Activated;

            await AsyncExtensions.WaitForConditionAsync(AllContinuousActionsFinished);
            if (_lastStatesBehaviour == null || !_lastStatesBehaviour.IsActual)
            {
                _lastStatesBehaviour?.Dispose();
                _lastStatesBehaviour = CreateStatesBehaviour();
            }

            return _lastStatesBehaviour;
        }
    }
}
