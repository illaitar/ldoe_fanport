// PORTED_CLASS: Client.Models.Resources.Behaviour.StackingStatBehaviour
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Resources;
using Extensions;

namespace Client.Models.Resources.Behaviour
{
    public sealed class StackingStatBehaviour : StatBehaviour<StackingStatBehaviourDescription>
    {
        public enum ResourceDecreaseMethod
        {
            Proportional = 0,
            LockedFloor = 1,
        }

        private const float UpdatePeriodInSec = 1f;
        private readonly CharacterModel _characterModel;
        private readonly double[] _thresholds;
        private readonly IDebugLogger _logger;
        private int _currentStackIndex;
        private int _lockedFloorStackIndex;
        private bool _isCorrectingAmount;
        private StackingEffect _effect;
        private double _elapsedTimeToNextUpdate;

        public override bool IsSerializable
        {
            // PORTED_RVA: 0x4a2f0a8
            get => true;
        }

        // PORTED_RVA: 0x4a2f0b0
        public StackingStatBehaviour(IResource resource, StackingStatBehaviourDescription description, IDictionary<string, object> initNode)
            : base(resource, description)
        {
            _characterModel = (CharacterModel)resource.Entity;
            _thresholds = description.Thresholds;
            _lockedFloorStackIndex = initNode.GetInt("locked_floor_stack_index", 0);
            _resource.AmountChanged += OnAmountChanged;
            _characterModel.Effects.OnRemoved += OnEffectRemoved;
            _characterModel.Died += OnCharacterDied;
            if (_lockedFloorStackIndex > 0)
            {
                UpdatePassiveDecreaseThreshold();
            }

            _currentStackIndex = CalculateStackIndex(_resource.GetAmount());
            if (_currentStackIndex < 0)
            {
                return;
            }

            foreach (IEffect effect in _characterModel.Effects)
            {
                if (effect is StackingEffect stackingEffect && effect.Description.Id == _description.EffectId)
                {
                    _effect = stackingEffect;
                    break;
                }
            }

            if (_effect == null)
            {
                ApplyStackChange(_currentStackIndex);
            }
        }

        // PORTED_RVA: 0x4a2f938
        protected override void OnUpdate(double deltaTime)
        {
            _elapsedTimeToNextUpdate += deltaTime;
            if (_elapsedTimeToNextUpdate >= UpdatePeriodInSec)
            {
                UpdateLockedFloorStacks();
                _elapsedTimeToNextUpdate = 0.0;
            }
        }

        // PORTED_RVA: 0x4a2fa8c
        private void OnEffectRemoved(IEffect effect)
        {
            if (effect.Description.Id == _description.EffectId)
            {
                ResetState();
            }
        }

        // PORTED_RVA: 0x4a2fc00
        private void OnAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (_isCorrectingAmount)
            {
                return;
            }

            if (newValue < oldValue &&
                _description.LockCompletedStacksRequirement.Check(_characterModel, _characterModel.Context.Arguments))
            {
                double lockedFloor = GetLockedFloorValue();
                if (newValue < lockedFloor)
                {
                    SetStackingResource(lockedFloor);
                    return;
                }
            }

            int newStackIndex = CalculateStackIndex(newValue);
            if (newStackIndex != _currentStackIndex)
            {
                ApplyStackChange(newStackIndex);
            }
        }

        // PORTED_RVA: 0x4a2fe30
        private void OnCharacterDied(CharacterModel character)
        {
            SetStackingResource(0.0);
            ResetState();
        }

        // PORTED_RVA: 0x4a2fd6c
        private void SetStackingResource(double amount)
        {
            _isCorrectingAmount = true;
            _resource.SetAmount(amount);
            _isCorrectingAmount = false;
        }

        // PORTED_RVA: 0x4a2fbe0
        private void ResetState()
        {
            _currentStackIndex = -1;
            TryRemoveEffect();
            UpdatePassiveDecreaseThreshold();
        }

        // PORTED_RVA: 0x4a2f7ac
        private int CalculateStackIndex(double amount)
        {
            for (int i = 0; i < _thresholds.Length; i++)
            {
                if (amount < _thresholds[i])
                {
                    return i - 1;
                }
            }
            return _thresholds.Length - 1;
        }

        // PORTED_RVA: 0x4a2fd60
        private double GetLockedFloorValue()
        {
            return GetFloorValue(_lockedFloorStackIndex - 1);
        }

        // PORTED_RVA: 0x4a2feac
        private double GetFloorValue(int stackIndex)
        {
            if (stackIndex < 0)
            {
                return 0.0;
            }
            if (stackIndex < _thresholds.Length)
            {
                return _thresholds[stackIndex];
            }
            if (_resource is IMaximizedResource maximized)
            {
                return maximized.Maximum;
            }
            return _thresholds[_thresholds.Length - 1];
        }

        // PORTED_RVA: 0x4a2f814
        private void ApplyStackChange(int newStackIndex)
        {
            if (newStackIndex < 0)
            {
                TryRemoveEffect();
            }
            else
            {
                if (_effect == null)
                {
                    _effect = _characterModel.Effects.Add(_description.EffectId) as StackingEffect;
                }
                _effect?.SetStackIndex(newStackIndex);
            }
            _currentStackIndex = newStackIndex;
            UpdateLockedFloorStacks();
        }

        // PORTED_RVA: 0x4a2fe5c
        private void TryRemoveEffect()
        {
            if (_effect == null)
            {
                return;
            }
            _effect = null;
            foreach (IEffect effect in _characterModel.Effects.Where(e => e.Description.Id == _description.EffectId).ToList())
            {
                _characterModel.Effects.Remove(effect);
            }
        }

        // PORTED_RVA: 0x4a2f968
        private void UpdateLockedFloorStacks()
        {
            if (_description.LockCompletedStacksRequirement.Check(_characterModel, _characterModel.Context.Arguments))
            {
                int nextLocked = _currentStackIndex + 1;
                if (nextLocked > _lockedFloorStackIndex)
                {
                    _lockedFloorStackIndex = nextLocked;
                    UpdatePassiveDecreaseThreshold();
                }
            }
            else if (_lockedFloorStackIndex > 0)
            {
                ReleaseLockedFloorStacks(_lockedFloorStackIndex);
            }
        }

        // PORTED_RVA: 0x4a30030
        public void ReduceStacks(Nullable<int> stacksCount, ResourceDecreaseMethod resourceDecreaseMethod)
        {
            if (!stacksCount.HasValue)
            {
                stacksCount = CalculateStackIndex(_resource.GetAmount()) + 1;
            }
            ReleaseLockedFloorStacks(stacksCount.Value);
            _resource.SetAmount(CalculateDecreasedAmount());

            // PORTED_RVA: 0x4a30218
            double CalculateDecreasedAmount()
            {
                double currentAmount = _resource.GetAmount();
                int currentStack = CalculateStackIndex(currentAmount);
                if (currentStack < 0)
                {
                    return 0.0;
                }
                double floor = GetFloorValue(currentStack);
                double nextFloor = GetFloorValue(currentStack + 1);
                double fraction = 0.0;
                if (resourceDecreaseMethod == ResourceDecreaseMethod.Proportional && nextFloor - floor > 0.0)
                {
                    fraction = (currentAmount - floor) / (nextFloor - floor);
                }
                int count = stacksCount.Value;
                double newFloor = GetFloorValue(currentStack - count);
                double newNextFloor = GetFloorValue(currentStack - count + 1);
                return newFloor + fraction * (newNextFloor - newFloor);
            }
        }

        // PORTED_RVA: 0x4a2ffb4
        private void ReleaseLockedFloorStacks(int stacksCount)
        {
            _lockedFloorStackIndex = Math.Max(0, _lockedFloorStackIndex - stacksCount);
            UpdatePassiveDecreaseThreshold();
        }

        // PORTED_RVA: 0x4a2f6b8
        private void UpdatePassiveDecreaseThreshold()
        {
            PassiveDecreaseStatBehaviour passiveDecrease = _characterModel.StatsBehaviours.FindBehaviour<PassiveDecreaseStatBehaviour>(_resource.Id);
            if (passiveDecrease != null)
            {
                passiveDecrease.Floor = GetFloorValue(_lockedFloorStackIndex - 1);
            }
        }

        // PORTED_RVA: 0x4a30380
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("locked_floor_stack_index", _lockedFloorStackIndex);
            writer.WriteDictionaryEnd();
        }
    }
}
