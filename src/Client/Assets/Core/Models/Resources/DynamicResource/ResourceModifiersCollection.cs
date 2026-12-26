// PORTED_CLASS: Assets.Core.Models.Resources.DynamicResource.ResourceModifiersCollection
using System;
using System.Collections;
using System.Collections.Generic;

namespace Assets.Core.Models.Resources.DynamicResource
{
    public sealed class ResourceModifiersCollection : IEnumerable<KeyValuePair<DynamicResourceModifier, int>>, IEnumerable
    {
        private readonly Func<double, double, double> _addAmountOperator;
        private readonly Func<double, double, double> _removeAmountOperator;
        private readonly Dictionary<DynamicResourceModifier, int> _modifiers = new Dictionary<DynamicResourceModifier, int>();
        private readonly double _emptyDefaultAmount;

        // PORTED_RVA: 0x5c3d34c
        // PORTED_RVA: 0x5c3d354
        public double TotalAmount { get; private set; }

        // PORTED_RVA: 0x5c38900
        public ResourceModifiersCollection(double emptyDefaultAmount, Func<double, double, double> addAmountOperator, Func<double, double, double> removeAmountOperator)
        {
            _emptyDefaultAmount = emptyDefaultAmount;
            TotalAmount = emptyDefaultAmount;
            _addAmountOperator = addAmountOperator;
            _removeAmountOperator = removeAmountOperator;
        }

        // PORTED_RVA: 0x5c39424
        public void Add(DynamicResourceModifier modifier)
        {
            if (_modifiers.TryGetValue(modifier, out int count))
            {
                _modifiers[modifier] = count + 1;
            }
            else
            {
                _modifiers[modifier] = 1;
            }

            TotalAmount = _addAmountOperator(TotalAmount, modifier.Amount);
        }

        // PORTED_RVA: 0x5c395f8
        public bool Remove(DynamicResourceModifier modifier)
        {
            if (!_modifiers.TryGetValue(modifier, out int count))
            {
                return false;
            }

            if (count < 2)
            {
                _modifiers.Remove(modifier);
            }
            else
            {
                _modifiers[modifier] = count - 1;
            }

            TotalAmount = _removeAmountOperator(TotalAmount, modifier.Amount);
            return true;
        }

        // PORTED_RVA: 0x5c39bb0
        public void Clear()
        {
            _modifiers.Clear();
            TotalAmount = _emptyDefaultAmount;
        }

        // PORTED_RVA: 0x5c38dd4
        public double GetAmountForUi()
        {
            double result = _emptyDefaultAmount;
            foreach (KeyValuePair<DynamicResourceModifier, int> pair in _modifiers)
            {
                DynamicResourceModifier modifier = pair.Key;
                int count = pair.Value;
                if (!modifier.HiddenInUi && count >= 1)
                {
                    for (int i = 0; i < count; i++)
                    {
                        result = _addAmountOperator(result, modifier.Amount);
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x5c3d35c
        public IEnumerator<KeyValuePair<DynamicResourceModifier, int>> GetEnumerator()
        {
            return _modifiers.GetEnumerator();
        }

        // PORTED_RVA: 0x5c3d3f8
        IEnumerator IEnumerable.GetEnumerator()
        {
            return _modifiers.GetEnumerator();
        }
    }
}
