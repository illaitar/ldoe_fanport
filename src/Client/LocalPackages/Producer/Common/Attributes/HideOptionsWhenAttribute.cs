// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.HideOptionsWhenAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true)]
    public class HideOptionsWhenAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8f18
        public string DependsOn { get; }

        // PORTED_RVA: 0x44d8f20
        public string[] WhenValues { get; }

        // PORTED_RVA: 0x44d8f28
        public string[] OptionsToHide { get; }

        // PORTED_RVA: 0x44d8f30
        public HideOptionsWhenAttribute(string dependsOn, string[] whenValues, string[] optionsToHide)
        {
            DependsOn = dependsOn;
            WhenValues = whenValues;
            OptionsToHide = optionsToHide;
        }
    }
}
