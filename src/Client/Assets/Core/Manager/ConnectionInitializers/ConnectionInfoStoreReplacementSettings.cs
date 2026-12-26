using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Manager.ConnectionInitializers
{
    public class ConnectionInfoStoreReplacementSettings
    {
        public bool Enable { get; }

        public ConnectionInfoStoreReplacementSettings(IDictionary<string, object> node)
        {
            Enable = node.GetBool("enable", false);
        }
    }
}
