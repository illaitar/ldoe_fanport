// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.GraphKindsAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class GraphKindsAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8e40
        public global::System.Collections.Generic.IReadOnlyList<global::LocalPackages.Producer.Common.Descriptions.ProducerGraphKind> Kinds { get; }

        // PORTED_RVA: 0x44d8e48
        public GraphKindsAttribute(params global::LocalPackages.Producer.Common.Descriptions.ProducerGraphKind[] kinds)
        {
            Kinds = kinds ?? global::System.Array.Empty<global::LocalPackages.Producer.Common.Descriptions.ProducerGraphKind>();
        }
    }
}
