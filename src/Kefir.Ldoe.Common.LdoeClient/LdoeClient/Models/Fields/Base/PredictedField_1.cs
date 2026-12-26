// PORTED_CLASS: LdoeClient.Models.Fields.Base.PredictedField`1
using System.Collections.Generic;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;

namespace LdoeClient.Models.Fields.Base
{
    public abstract class PredictedField<T> : IPredictedField<T>, IField<T>, IListener
    {
        private readonly IPredictionUpdater<IEntity> _updater;
        private bool _isDirty;
        private bool _isPredicted;
        private T _predictedValue;
        private T _oldValue;

        // PORTED_RVA: 0x771937c
        // PORTED_RVA: 0x771942c
        public event FieldChangedHandler<T> ValueChanged;

        protected abstract T OriginalValue { get; }

        // PORTED_RVA: 0x7719b94
        public T Value => _isPredicted ? _predictedValue : OriginalValue;

        // PORTED_RVA: 0x7719bb4
        public bool IsPredicted => _isPredicted;

        // PORTED_RVA: 0x77194dc
        protected PredictedField(IPredictionUpdater<IEntity> updater)
        {
            _updater = updater;
        }

        // PORTED_RVA: 0x771950c
        public void Predict(T newValue)
        {
            T current = Value;
            if (!AreEqual(current, newValue))
            {
                _oldValue = current;
                _isDirty = true;
                _isPredicted = true;
                _predictedValue = newValue;
            }
        }

        // PORTED_RVA: 0x771958c
        public void ClearPrediction()
        {
            if (_isPredicted && !AreEqual(_predictedValue, OriginalValue))
            {
                _isDirty = true;
                _isPredicted = false;
                _oldValue = _predictedValue;
            }
        }

        // PORTED_RVA: 0x77195f0
        protected void TryMarkDirty(T oldValue)
        {
            if (_isDirty)
            {
                return;
            }
            if (_isPredicted)
            {
                oldValue = _predictedValue;
            }
            if (!AreEqual(oldValue, OriginalValue))
            {
                _oldValue = oldValue;
                _isDirty = true;
                _isPredicted = false;
            }
        }

        // PORTED_RVA: 0x7719674
        private void OnPredictionUpdated()
        {
            Update();
        }

        // PORTED_RVA: 0x7719678
        private void OnUpdated(long ts)
        {
            Update();
        }

        // PORTED_RVA: 0x771967c
        private void Update()
        {
            if (_isDirty)
            {
                _isDirty = false;
                ValueChanged?.Invoke(_updater.Entity.Id, _oldValue, Value);
            }
        }

        // PORTED_RVA: 0x7719818
        private bool AreEqual(T first, T second)
        {
            return EqualityComparer<T>.Default.Equals(first, second);
        }

        // PORTED_RVA: 0x771985c
        public virtual void AddListener()
        {
            _updater.Updated += OnUpdated;
            _updater.PredictionUpdated += OnPredictionUpdated;
        }

        // PORTED_RVA: 0x77199f4
        public virtual void RemoveListener()
        {
            _updater.Updated -= OnUpdated;
            _updater.PredictionUpdated -= OnPredictionUpdated;
        }
    }
}
