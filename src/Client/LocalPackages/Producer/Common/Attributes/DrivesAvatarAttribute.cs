// PORTED_CLASS: LocalPackages.Producer.Common.Attributes.DrivesAvatarAttribute
using System;
namespace LocalPackages.Producer.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class DrivesAvatarAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x44d8c14
        public bool UntilStopped { get; }

        // PORTED_RVA: 0x44d8c1c
        public DrivesAvatarAttribute(bool untilStopped = false)
        {
            UntilStopped = untilStopped;
        }
    }
}
