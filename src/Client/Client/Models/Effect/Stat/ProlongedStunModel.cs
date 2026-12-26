// PORTED_CLASS: Client.Models.Effect.Stat.ProlongedStunModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.StatesBehaviours;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Client.Models.Common;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Client.Models.Effect.Stat
{
    public sealed class ProlongedStunModel : IUpdated, IModel, ISerializableObject
    {
        private readonly float _duration;
        private readonly float _delay;
        private readonly ActualStatesBehaviour _statesBehaviour;
        private StunEffectState _state;
        private double _elapsedTime;
        private bool _isStateUpdated;
        private IAwaiter<Unit> _updateAwaiter = CompletedAwaiter.Default<Unit>();

        // PORTED_RVA: 0x4c732a4
        public bool IsSerializable => true;

        // PORTED_RVA: 0x4c732ac
        private float Threshold => _state switch
        {
            StunEffectState.Inactive => _delay,
            StunEffectState.Active => _duration,
            _ => throw new ArgumentOutOfRangeException()
        };

        // PORTED_RVA: 0x4c71e90
        public ProlongedStunModel(CharacterModel character, ProlongedStateStunDescription description)
        {
            _duration = description.Duration;
            _delay = description.CalculateRandomDelay(character);
            _state = StunEffectState.Inactive;
            _elapsedTime = 0.0;
            _statesBehaviour = CreateStatesBehaviour(character);
        }

        // PORTED_RVA: 0x4c721fc
        public ProlongedStunModel(CharacterModel character, ProlongedStateStunDescription description, IDictionary<string, object> initNode)
        {
            _duration = description.Duration;
            _delay = initNode.GetFloat("delay", 0f);
            _state = (StunEffectState)initNode.GetInt("state", 0);
            _elapsedTime = initNode.GetDouble("elapsed_time", 0.0);
            _statesBehaviour = CreateStatesBehaviour(character);
        }

        // PORTED_RVA: 0x4c73308
        private static ActualStatesBehaviour CreateStatesBehaviour(CharacterModel character)
        {
            return new ActualStatesBehaviour(
                character,
                new StatesBehaviour.ConfigInfo(
                    softLockEnabled: true,
                    footApplyDuration: 0.1,
                    revertDelay: 2.0));
        }

        // PORTED_RVA: 0x4c72574
        public void Update(double deltaTime)
        {
            if (_updateAwaiter != null && !_updateAwaiter.IsCompleted)
            {
                return;
            }

            if (_elapsedTime >= Threshold)
            {
                _updateAwaiter = UpdateState();
                _elapsedTime = 0.0;
            }
            else
            {
                _elapsedTime += deltaTime;
            }
        }

        // PORTED_RVA: 0x4c72384
        public async void Stop()
        {
            await _updateAwaiter;
            DeactivateStun();
        }

        // PORTED_RVA: 0x4c73520
        public StunEffectState? TakeUpdatedState()
        {
            if (!_isStateUpdated)
            {
                return null;
            }
            _isStateUpdated = false;
            return _state;
        }

        // PORTED_RVA: 0x4c73458
        private async IAwaiter<Unit> UpdateState()
        {
            StunEffectState newState = _state == StunEffectState.Inactive
                ? await ActivateStun()
                : await DeactivateStun();
            if (newState != _state)
            {
                _state = newState;
                _isStateUpdated = true;
            }
            return Unit.unit;
        }

        // PORTED_RVA: 0x4c73590
        private async IAwaiter<StunEffectState> ActivateStun()
        {
            if (await _statesBehaviour.HasResponse)
            {
                await _statesBehaviour.Apply();
                return StunEffectState.Active;
            }
            return StunEffectState.Inactive;
        }

        // PORTED_RVA: 0x4c73658
        private async IAwaiter<StunEffectState> DeactivateStun()
        {
            if (await _statesBehaviour.HasResponse)
            {
                await _statesBehaviour.Revert();
            }
            return StunEffectState.Inactive;
        }

        // PORTED_RVA: 0x4c73720
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("delay", _delay);
            writer.NextValue();
            writer.WriteKeyValue("state", (int)_state);
            writer.NextValue();
            writer.WriteKeyValue("elapsed_time", _elapsedTime);
            writer.WriteDictionaryEnd();
        }
    }
}
