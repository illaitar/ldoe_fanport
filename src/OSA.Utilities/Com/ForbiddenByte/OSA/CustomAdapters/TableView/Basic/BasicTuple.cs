// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic.BasicTuple
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic
{
    public class BasicTuple : global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITuple
    {
        private global::System.Collections.IList _Values;

        // PORTED_RVA: 0x904cdcc
        public int Length
        {
            get => _Values.Count;
        }

        // PORTED_RVA: 0x904ce70
        public BasicTuple()
        {
        }

        // PORTED_RVA: 0x904ce78
        public BasicTuple(global::System.Collections.IList values, bool cloneList = false)
        {
            ResetValues(values, cloneList);
        }

        // PORTED_RVA: 0x904d110
        public object GetValue(int index)
        {
            return _Values[index];
        }

        // PORTED_RVA: 0x904d1b8
        public void SetValue(int index, object value)
        {
            _Values[index] = value;
        }

        // PORTED_RVA: 0x904ceac
        public void ResetValues(global::System.Collections.IList newValues, bool cloneList)
        {
            if (cloneList)
            {
                _Values = new object[newValues.Count];
                for (int i = 0; i < newValues.Count; ++i)
                    _Values[i] = newValues[i];
            }
            else
            {
                _Values = newValues;
            }
        }
    }
}
