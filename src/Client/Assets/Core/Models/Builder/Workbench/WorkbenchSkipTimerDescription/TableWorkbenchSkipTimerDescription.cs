// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.WorkbenchSkipTimerDescription.TableWorkbenchSkipTimerDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench.WorkbenchSkipTimerDescription
{
    public class TableWorkbenchSkipTimerDescription : Description.Description, IWorkbenchSkipTimerDescription, IDescription, IIdentified
    {
        private readonly SortedList<int, double> _table;
        private readonly int _min;

        // PORTED_RVA: 0x5ea8fac
        // PORTED_RVA: 0x5ea8fb4
        public string Resource { get; private set; }

        // PORTED_RVA: 0x5ea8fbc
        public TableWorkbenchSkipTimerDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _table = new SortedList<int, double>();
            Resource = descrNode.GetString("resource", string.Empty);
            IDictionary<string, object> selector = descrNode.GetNode("selector");
            foreach (KeyValuePair<string, object> kvp in selector)
            {
                _table[int.Parse(kvp.Key)] = Convert.ToDouble(kvp.Value);
            }

            _min = descrNode.GetInt("min", 0);
        }

        // PORTED_RVA: 0x5ea9404
        public double Generate(double from)
        {
            int prevKey = 0;
            int nextKey = 0;
            using (IEnumerator<KeyValuePair<int, double>> enumerator = _table.GetEnumerator())
            {
                while (true)
                {
                    prevKey = nextKey;
                    if (!enumerator.MoveNext())
                    {
                        nextKey = 0;
                        break;
                    }

                    nextKey = enumerator.Current.Key;
                    if (nextKey >= from)
                    {
                        break;
                    }
                }
            }

            double prevVal = _table.ContainsKey(prevKey) ? _table[prevKey] : 0.0;
            double nextVal = _table.ContainsKey(nextKey) ? _table[nextKey] : 0.0;
            int value = (int)(prevVal + (from - prevKey) * ((nextVal - prevVal) / (nextKey - prevKey)));
            return value <= _min ? _min : value;
        }
    }
}
