// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.NodeCategoryAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class NodeCategoryAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d9048
        public string Category { get; }

        // PORTED_RVA: 0x44d9050
        public NodeCategoryAttribute(string category)
        {
            Category = category;
        }
    }
}
