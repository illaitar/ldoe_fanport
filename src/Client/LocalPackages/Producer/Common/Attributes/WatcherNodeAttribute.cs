// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.WatcherNodeAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class WatcherNodeAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d93bc
        public string Reason { get; }

        // PORTED_RVA: 0x44d93c4
        public WatcherNodeAttribute(string reason)
        {
            Reason = reason;
        }
    }
}
