// PORTED_CLASS: Assets.Core.Models.Transport.View.TransportViews
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Transport.View
{
    public class TransportViews : DebugDictionary<string, TransportView>
    {
        // PORTED_RVA: 0x5b926e4
        public TransportViews(IDictionary<string, object> node)
        {
            foreach (KeyValuePair<string, object> pair in node)
            {
                Add(pair.Key, new TransportView((IDictionary<string, object>)pair.Value));
            }
        }
    }
}
