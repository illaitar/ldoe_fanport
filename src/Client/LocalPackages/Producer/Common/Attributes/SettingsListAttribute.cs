// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.SettingsListAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class SettingsListAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d92a8
        public string TitleKey { get; }

        // PORTED_RVA: 0x44d92b0
        public SettingsListAttribute(string titleKey = "id")
        {
            TitleKey = titleKey;
        }
    }
}
