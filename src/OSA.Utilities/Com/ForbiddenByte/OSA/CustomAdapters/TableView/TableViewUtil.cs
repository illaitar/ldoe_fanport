// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableViewUtil
using System.Collections.Generic;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView
{
    public static class TableViewUtil
    {
        // PORTED_RVA: 0x6874ed4
        public static TTuple CreateTupleWithEmptyValues<TTuple>(int length) where TTuple : ITuple, new()
        {
            var values = new List<object>(length);
            for (int i = 0; i < length; i++)
                values.Add(null);

            var tuple = new TTuple();
            tuple.ResetValues(values, false);
            return tuple;
        }
    }
}
