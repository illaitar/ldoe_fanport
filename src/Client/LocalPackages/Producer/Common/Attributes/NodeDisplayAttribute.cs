// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.NodeDisplayAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class NodeDisplayAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d9080
        public string DisplayName { get; }

        // PORTED_RVA: 0x44d9088
        public string Description { get; }

        // PORTED_RVA: 0x44d9090
        public float ColorR { get; }

        // PORTED_RVA: 0x44d9098
        public float ColorG { get; }

        // PORTED_RVA: 0x44d90a0
        public float ColorB { get; }

        // PORTED_RVA: 0x44d90a8
        public bool CanConnect { get; }

        // PORTED_RVA: 0x44d90b0
        public bool HasOutputPort { get; }

        // PORTED_RVA: 0x44d90b8
        public int MinSchemaVersion { get; }

        // PORTED_RVA: 0x44d90c0
        public NodeDisplayAttribute(string displayName, string description, float colorR, float colorG, float colorB, bool canConnect = true, bool hasOutputPort = true, int minSchemaVersion = 1)
        {
            DisplayName = displayName;
            Description = description;
            ColorR = colorR;
            ColorG = colorG;
            ColorB = colorB;
            CanConnect = canConnect;
            HasOutputPort = hasOutputPort;
            MinSchemaVersion = minSchemaVersion;
        }
    }
}
