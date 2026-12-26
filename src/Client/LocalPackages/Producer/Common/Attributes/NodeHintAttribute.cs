// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.NodeHintAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class NodeHintAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d9154
        public string Template { get; }

        // PORTED_RVA: 0x44d915c
        public NodeHintAttribute(string template)
        {
            Template = template;
        }
    }
}
