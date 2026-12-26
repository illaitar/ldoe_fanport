// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.NodeSearchAliasesAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class NodeSearchAliasesAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d918c
        public string[] Aliases { get; }

        // PORTED_RVA: 0x44d9194
        public NodeSearchAliasesAttribute(params string[] aliases)
        {
            Aliases = aliases ?? global::System.Array.Empty<string>();
        }
    }
}
