// PORTED_CLASS: Assets.Core.Models.Characters.MaximumMoveBlendCalculator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Core.Models.Typed;

namespace Assets.Core.Models.Characters
{
    public sealed class MaximumMoveBlendCalculator : IDisposable
    {
        private IEntity _entity;
        private float _maximumMoveBlendCached;
        private int _speedTrapState;
        private float _slowSpeed;
        private readonly ConsumableResource _defecateResource;
        private IAmount _maximumMoveBlendAmount;
        private IAmountObserver _maximumMoveBlendAmountObserver;
        private bool _isDirty;
        private bool _isAttached;
        private bool _isDisposed;

        // PORTED_RVA: 0x5e40320
        // PORTED_RVA: 0x5e405e0
        public event Action MaximumMoveBlendChanged;

        // PORTED_RVA: 0x5e3fc6c
        public MaximumMoveBlendCalculator(IEntity entity)
        {
            _entity = entity;
            _isDirty = true;
            _maximumMoveBlendAmount = _entity.Context.References.Amounts["maximum_move_blend"].Amount;
            _maximumMoveBlendAmountObserver = FactoryManager.Factory.Build<IAmountObserver>((_maximumMoveBlendAmount as ITyped).Type, new object[] { _entity, _maximumMoveBlendAmount });
        }

        // PORTED_RVA: 0x5e4c440
        private void OnMaximumMoveBlendChanged(IAmountObserver observer)
        {
            _isDirty = true;
            MaximumMoveBlendChanged?.Invoke();
        }

        // PORTED_RVA: 0x5e403bc
        public void Attach()
        {
            if (!_isDisposed && !_isAttached && _maximumMoveBlendAmountObserver != null)
            {
                _isAttached = true;
                _maximumMoveBlendAmountObserver.Changed += OnMaximumMoveBlendChanged;
                _maximumMoveBlendAmountObserver.Attach();
            }
        }

        // PORTED_RVA: 0x5e4067c
        public void Detach()
        {
            if (_isAttached && _maximumMoveBlendAmountObserver != null)
            {
                _isAttached = false;
                _maximumMoveBlendAmountObserver.Changed -= OnMaximumMoveBlendChanged;
                _maximumMoveBlendAmountObserver.Detach();
            }
        }

        // PORTED_RVA: 0x5e40d14
        public void IncSpeedTrapState(float slowSpeed)
        {
            _slowSpeed = slowSpeed;
            _isDirty = true;
            _speedTrapState++;
        }

        // PORTED_RVA: 0x5e40dd8
        public void DecSpeedTrapState()
        {
            _isDirty = true;
            _speedTrapState--;
        }

        // PORTED_RVA: 0x5e40e10
        public void ClearSpeedTrapState()
        {
            _speedTrapState = 0;
            _isDirty = true;
        }

        // PORTED_RVA: 0x5e472c0
        public float GetMaximumMoveBlend(bool force = false)
        {
            if (_isDirty || force)
            {
                _maximumMoveBlendCached = Calculate();
                _isDirty = false;
            }

            return _maximumMoveBlendCached;
        }

        // PORTED_RVA: 0x5e4c464
        private float Calculate()
        {
            double value = _maximumMoveBlendAmount.Generate(_entity);
            if (_speedTrapState > 0)
            {
                value *= _slowSpeed;
            }

            return (float)value;
        }

        // PORTED_RVA: 0x5e4085c
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            Detach();
            MaximumMoveBlendChanged = null;
            _maximumMoveBlendAmountObserver = null;
            _maximumMoveBlendAmount = null;
            _entity = null;
        }
    }
}
