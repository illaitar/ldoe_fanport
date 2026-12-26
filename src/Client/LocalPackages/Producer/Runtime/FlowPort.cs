// PORTED_CLASS: LocalPackages.Producer.Runtime.FlowPort
using System;

namespace LocalPackages.Producer.Runtime
{
    public readonly struct FlowPort : IEquatable<FlowPort>
    {
        private const string DefaultName = "out";
        private readonly string _name;

        // PORTED_RVA: 0x5c2f448
        public static readonly FlowPort Default = new FlowPort(DefaultName);
        public static readonly FlowPort Result = new FlowPort("result");
        public static readonly FlowPort Outcome = new FlowPort("outcome");

        // PORTED_RVA: 0x5c28af0
        public string Name => string.IsNullOrEmpty(_name) ? DefaultName : _name;

        // PORTED_RVA: 0x5c2f214
        public bool IsDefault => Equals(Default);

        // PORTED_RVA: 0x5c2db08
        public FlowPort(string name)
        {
            _name = string.IsNullOrEmpty(name) ? DefaultName : name;
        }

        // PORTED_RVA: 0x5c2dbb4
        public bool Equals(FlowPort other)
        {
            return string.Equals(Name, other.Name, StringComparison.Ordinal);
        }

        // PORTED_RVA: 0x5c2f290
        public override bool Equals(object obj)
        {
            return obj is FlowPort other && Equals(other);
        }

        // PORTED_RVA: 0x5c2f320
        public override int GetHashCode()
        {
            return StringComparer.Ordinal.GetHashCode(Name);
        }

        // PORTED_RVA: 0x5c2f3f4
        public override string ToString()
        {
            return Name;
        }
    }
}
