// PORTED_CLASS: Assets.Core.Models.Calculators.BaseTableCalculator
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Calculators
{
    public abstract class BaseTableCalculator : Calculator
    {
        private readonly SortedList<int, double> selector = new SortedList<int, double>();
        private readonly int _min;

        // PORTED_RVA: 0x5e706a4
        protected BaseTableCalculator(IDictionary<string, object> descrNode) : base(descrNode)
        {
            foreach (KeyValuePair<string, object> pair in descrNode.GetNode("selector"))
            {
                selector[int.Parse(pair.Key)] = Convert.ToDouble(pair.Value);
            }
            _min = descrNode.GetInt("min");
        }

        // PORTED_RVA: 0x5e70b20
        protected double Calculate(double input)
        {
            int index = 0;
            int prevKey = 0;
            int nextKey = 0;
            bool found = false;
            foreach (KeyValuePair<int, double> pair in selector)
            {
                nextKey = pair.Key;
                if (input < nextKey)
                {
                    found = true;
                    break;
                }
                index++;
                prevKey = nextKey;
            }
            if (!found)
            {
                nextKey = 0;
                if (selector.Count > 1)
                {
                    nextKey = selector.Keys[selector.Count - 2];
                }
            }
            double y1 = selector.ContainsKey(prevKey) ? selector[prevKey] : 0.0;
            double y2 = selector.ContainsKey(nextKey) ? selector[nextKey] : 0.0;
            double result = y1 + (input - prevKey) * ((y2 - y1) / (nextKey - prevKey));
            if (result < _min)
            {
                result = _min;
            }
            return result;
        }
    }
}
