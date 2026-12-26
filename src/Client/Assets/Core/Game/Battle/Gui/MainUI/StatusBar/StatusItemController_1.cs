// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.StatusBar.StatusItemController`1
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Any.SpeechHud;
using Assets.Core.Extensions;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Effects;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.Description;
using Client.Models.Resources.Behaviour;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.StatusBar
{
    public class StatusItemController<T> : UpdatedBaseCoreController where T : IResource
    {
        private const int Duration = 3;
        private const int Delay = 30;
        private const float SpeechOffset = 2.5f;
        protected T Resource;
        private readonly EntityContext _context;
        private readonly StatusItemContainer _container;
        private readonly Transform _targetTransform;
        private readonly IAmount _criticalAmount;
        private readonly IAmount _damageAmount;
        private readonly SpeechController _speechController;
        private readonly string _criticalStr;
        private readonly string _damageStr;
        private readonly bool _speakCriticalOnDecrease;
        private readonly Effects _effects;
        private readonly HashSet<string> _resourceEffects;
        private readonly double[] _stackThresholds;
        private readonly double _resourceMaxAmount;
        private IAwaiter<Unit> _speechCritical;
        private IAwaiter<Unit> _speechDamage;
        private float _prevResourceAmount;
        private ITimeEffect _effect;
        private double _effectProgress;
        private bool _pendingHide;
        private int _pendingState;
        private float _pendingStackProgress;
        private float _pendingStackStart;
        private int _lastStackState;

        // PORTED_RVA: 0x7b83e2c
        public StatusItemController(
            EntityContext context,
            StatusItemContainer container,
            Transform targetTransform,
            T resource,
            IAmount criticalAmount,
            IAmount damageAmount,
            SpeechController speechController,
            string criticalStr,
            string damageStr,
            bool speakCriticalOnDecrease = false)
        {
            _resourceEffects = new HashSet<string>();
            _speechCritical = CompletedAwaiter.Default<Unit>();
            _speechDamage = CompletedAwaiter.Default<Unit>();
            _pendingStackProgress = -1f;
            _pendingState = -1;
            _context = context;
            _container = container;
            _targetTransform = targetTransform;
            _criticalAmount = criticalAmount;
            _damageAmount = damageAmount;
            _speechController = speechController;
            _criticalStr = criticalStr;
            _damageStr = damageStr;
            Resource = resource;
            _speakCriticalOnDecrease = speakCriticalOnDecrease;
            _effects = _context.Player.Character.Effects;
            ResourceDescription description = Resource.GetDescription<ResourceDescription>();
            if (description == null)
            {
                return;
            }

            _resourceEffects.Add(description.Behaviours.OfType<EffectStatBehaviourDescription>().Select(behaviour => behaviour.EffectId));
            StackingStatBehaviourDescription stackingBehaviour = description.Behaviours.OfType<StackingStatBehaviourDescription>().FirstOrDefault();
            if (stackingBehaviour == null)
            {
                return;
            }

            _stackThresholds = stackingBehaviour.Thresholds;
            _resourceEffects.Add(stackingBehaviour.EffectId);
            _resourceMaxAmount = Resource is IMaximizedResource maximizedResource ? maximizedResource.Maximum : 100.0;
            _container.DangerousStackLevel = stackingBehaviour.DangerousStackLevel;
        }

        // PORTED_RVA: 0x7b84538
        protected override void OnActivate()
        {
            _effect = _effects.EffectsData.FirstOrDefault(effect => effect is ITimeEffect && _resourceEffects.Contains(effect.Description.Id)) as ITimeEffect;
            _effectProgress = _effect == null ? 0.0 : _effect.Progress;
            _container.DrawProgressImmediate(GetProgress());
            UpdateState(GetAmount());
            _effects.OnAdded += OnEffectsAdded;
            _effects.OnRemoved += OnEffectsRemoved;
            _effects.OnEffectReset += OnEffectReset;
            Resource.AmountChanged += OnResourceChanged;
        }

        // PORTED_RVA: 0x7b8489c
        protected override void OnDeactivate()
        {
            _effects.OnAdded -= OnEffectsAdded;
            _effects.OnRemoved -= OnEffectsRemoved;
            _effects.OnEffectReset -= OnEffectReset;
            Resource.AmountChanged -= OnResourceChanged;
            _pendingHide = false;
            _pendingState = -1;
            if (_container.Root.activeSelf)
            {
                _container.Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x7b84a74
        private void OnEffectReset(IEffect effect)
        {
            if (_effect != effect)
            {
                return;
            }

            _effectProgress = 0.0;
            if (!_pendingHide)
            {
                _container.DrawProgress(GetEffectProgress(_effect));
            }
        }

        // PORTED_RVA: 0x7b84ab8
        protected override void OnUpdate(double deltaTime)
        {
            if (_effect != null)
            {
                _effectProgress += deltaTime;
                if (_pendingState < 0 && !_pendingHide)
                {
                    _container.DrawProgress(GetEffectProgress(_effect));
                }
            }

            if (_pendingState >= 0 && _container.HasReachedTarget)
            {
                _container.CriticalState.State = _pendingState;
                if (_stackThresholds != null)
                {
                    _container.SetStackCount(_pendingState);
                    if (_pendingStackProgress >= 0f)
                    {
                        _container.DrawProgressImmediate(_pendingStackStart);
                        _container.ContinueDrawProgress(_pendingStackProgress);
                        _pendingStackProgress = -1f;
                    }
                }

                _pendingState = -1;
            }

            if (_pendingHide && _container.HasReachedTarget)
            {
                _pendingHide = false;
                if (_container.Root.activeSelf)
                {
                    _container.Root.SetActive(false);
                }
            }
        }

        // PORTED_RVA: 0x7b84bf0
        private void OnEffectsRemoved(IEffect effect)
        {
            if (_effect != effect)
            {
                return;
            }

            _effect = null;
            _lastStackState = 0;
            _pendingState = -1;
            if (_container.CriticalState.State > 0)
            {
                _container.CriticalState.State = 0;
            }

            _container.SetStackCount(0);
            _container.DrawProgressImmediate(GetProgress());
        }

        // PORTED_RVA: 0x7b84cbc
        private void OnEffectsAdded(IEffect effect)
        {
            if (!(effect is ITimeEffect timeEffect) || !_resourceEffects.Contains(effect.Description.Id))
            {
                return;
            }

            _effect = timeEffect;
            _effectProgress = 0.0;
            if (!_pendingHide)
            {
                _container.DrawProgress(GetProgress());
            }
        }

        // PORTED_RVA: 0x7b84e90
        private void OnResourceChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateState(GetAmount());
        }

        // PORTED_RVA: 0x7b84ec8
        protected virtual float GetAmount()
        {
            return (float)Resource.GetAmount();
        }

        // PORTED_RVA: 0x7b84f74
        private void UpdateState(float value)
        {
            if (_stackThresholds != null)
            {
                UpdateStackState(value);
                return;
            }

            double generatedDamage = _damageAmount.Generate(_context.Player, _context.Arguments);
            float damageThreshold = float.IsPositiveInfinity((float)generatedDamage) ? int.MinValue : (int)generatedDamage;
            float diffDamage = value - damageThreshold;
            bool isCritical;
            if (diffDamage < 0f)
            {
                double generatedCritical = _criticalAmount.Generate(_context.Player, _context.Arguments);
                isCritical = value >= (float)generatedCritical;
            }
            else
            {
                isCritical = false;
            }

            bool isActive = diffDamage >= 0f || isCritical;
            bool wasActive = _container.Root.activeSelf;
            if (wasActive && !isActive)
            {
                _pendingHide = true;
                _pendingState = -1;
                _container.DrawProgress(0f);
                _prevResourceAmount = value;
                return;
            }

            if (!isActive)
            {
                _container.Root.SetSafeActive(false);
            }
            else
            {
                _pendingHide = false;
                _container.Root.SetSafeActive(true);
                if (!wasActive)
                {
                    _container.ResetAnimations();
                }
            }

            int targetState = diffDamage >= 0f ? 1 : 0;
            if (_container.CriticalState.State != targetState)
            {
                if (isActive == wasActive)
                {
                    _pendingState = targetState;
                    _container.DrawProgress(GetProgress());
                }
                else
                {
                    _container.CriticalState.State = targetState;
                    _pendingState = -1;
                    _container.DrawProgressImmediate(GetProgress());
                }
            }
            else
            {
                _pendingState = -1;
                if (isActive != wasActive)
                {
                    _container.DrawProgressImmediate(0f);
                }

                _container.DrawProgress(GetProgress());
            }

            if (diffDamage >= 0f && !string.IsNullOrEmpty(_damageStr))
            {
                if (_speechDamage.IsCompleted)
                {
                    _speechDamage = DamageSpeech(_targetTransform);
                }
                else if (isCritical && !string.IsNullOrEmpty(_criticalStr) && _speechCritical.IsCompleted)
                {
                    if (_speakCriticalOnDecrease ? value < _prevResourceAmount : value > _prevResourceAmount)
                    {
                        _speechCritical = CriticalSpeech(_targetTransform);
                    }
                }
            }
            else if (isCritical && !string.IsNullOrEmpty(_criticalStr) && _speechCritical.IsCompleted)
            {
                if (_speakCriticalOnDecrease ? value < _prevResourceAmount : value > _prevResourceAmount)
                {
                    _speechCritical = CriticalSpeech(_targetTransform);
                }
            }

            _prevResourceAmount = value;
        }

        // PORTED_RVA: 0x7b85480
        private void UpdateStackState(float value)
        {
            int stackIndex = GetStackIndex(value);
            bool wasActive = _container.Root.activeSelf;
            if (wasActive && value <= 0f)
            {
                _pendingHide = true;
                _pendingState = -1;
                _lastStackState = 0;
                _container.CriticalState.State = 0;
                _container.SetStackCount(0);
                _container.DrawProgress(0f);
                _prevResourceAmount = value;
                return;
            }

            if (value <= 0f)
            {
                _container.Root.SetSafeActive(false);
            }
            else
            {
                _pendingHide = false;
                _container.Root.SetSafeActive(true);
                if (!wasActive)
                {
                    _container.ResetAnimations();
                }
            }

            int lastState = _lastStackState;
            int targetState = stackIndex + 1;
            if (targetState == lastState)
            {
                if (_pendingState < 0)
                {
                    if ((value > 0f) != wasActive)
                    {
                        _container.DrawProgressImmediate(0f);
                    }

                    _container.DrawProgress(GetStackProgress(value, stackIndex));
                    _prevResourceAmount = value;
                    return;
                }

                _pendingState = -1;
                _pendingStackProgress = -1f;
                _container.CriticalState.State = targetState;
                _container.SetStackCount(targetState);
                _container.DrawProgressImmediate(GetStackProgress(value, stackIndex));
            }
            else if ((value > 0f) == wasActive)
            {
                _lastStackState = targetState;
                _pendingState = targetState;
                _pendingStackProgress = GetStackProgress(value, stackIndex);
                if (targetState > lastState)
                {
                    _pendingStackStart = 0f;
                    _container.DrawProgress(1f, (1f - _container.CurrentProgress) + _pendingStackProgress);
                }
                else
                {
                    _pendingStackStart = 1f;
                    _container.DrawProgress(0f, _container.CurrentProgress + (1f - _pendingStackProgress));
                }
            }
            else
            {
                _container.CriticalState.State = targetState;
                _container.SetStackCount(targetState);
                _lastStackState = targetState;
                _pendingState = -1;
                _container.DrawProgressImmediate(GetStackProgress(value, stackIndex));
            }

            _prevResourceAmount = value;
        }

        // PORTED_RVA: 0x7b85750
        private int GetStackIndex(float amount)
        {
            for (int i = 0; i < _stackThresholds.Length; i++)
            {
                if (amount < _stackThresholds[i])
                {
                    return i - 1;
                }
            }

            return _stackThresholds.Length - 1;
        }

        // PORTED_RVA: 0x7b857bc
        private float GetStackProgress(float value, int stackIndex)
        {
            if (stackIndex < 0)
            {
                if (_stackThresholds.Length == 0)
                {
                    return 0f;
                }

                return Mathf.Clamp((float)(value / _stackThresholds[0]), 0f, 1f);
            }

            int nextIndex = stackIndex + 1;
            double start = _stackThresholds[stackIndex];
            double end = nextIndex < _stackThresholds.Length ? _stackThresholds[nextIndex] : _resourceMaxAmount;
            double range = end - start;
            if (range <= 0.0)
            {
                return 1f;
            }

            return Mathf.Clamp((float)((value - start) / range), 0f, 1f);
        }

        // PORTED_RVA: 0x7b85948
        private float GetProgress()
        {
            float amount = GetAmount();
            double generatedDamage = _damageAmount.Generate(_context.Player, _context.Arguments);
            float damageThreshold = float.IsPositiveInfinity((float)generatedDamage) ? int.MinValue : (int)generatedDamage;
            if (amount - damageThreshold < 0f)
            {
                double generatedCritical = _criticalAmount.Generate(_context.Player, _context.Arguments);
                if (amount >= (float)generatedCritical && _effect != null)
                {
                    return GetEffectProgress(_effect);
                }
            }

            return Mathf.Clamp(amount / damageThreshold, 0f, 1f);
        }

        // PORTED_RVA: 0x7b85b9c
        private float GetEffectProgress(ITimeEffect timeEffect)
        {
            if (timeEffect.Duration == 0f)
            {
                return 1f;
            }

            return (float)(timeEffect.Duration - _effectProgress) / timeEffect.Duration;
        }

        // PORTED_RVA: 0x7b85d1c
        private async IAwaiter<Unit> CriticalSpeech(Transform cachedTransform)
        {
            _speechController.ShowSpeech(cachedTransform, NotifyHudType.Neutral, NotifyHudPriority.Great, _criticalStr, Duration, SpeechOffset);
            await Task.Delay(30000);
            return Unit.unit;
        }

        // PORTED_RVA: 0x7b85dfc
        private async IAwaiter<Unit> DamageSpeech(Transform cachedTransform)
        {
            _speechController.ShowSpeech(cachedTransform, NotifyHudType.Bad, NotifyHudPriority.Great, _damageStr, Duration, SpeechOffset);
            await Task.Delay(30000);
            return Unit.unit;
        }
    }
}
