// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITupleExt
using System.Collections;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView
{
    public static class ITupleExt
    {
        // PORTED_RVA: 0x9043da0
        public static void CopyFrom(this ITuple tuple, IEnumerable list)
        {
            int i = 0;
            foreach (var item in list)
                tuple.SetValue(i++, item);
        }
    }
}
