// PORTED_CLASS: MarkupAttributes.ReadOnlyGroupAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class ReadOnlyGroupAttribute : DisableIfGroupAttribute
    {
        // PORTED_RVA: 0x8cb2040
        public ReadOnlyGroupAttribute(string path) : base(path, true)
        {
        }
    }
}
