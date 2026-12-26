// PORTED_CLASS: MarkupAttributes.ReadOnlyAttribute
using System;

namespace MarkupAttributes
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class ReadOnlyAttribute : DisableIfAttribute
    {
        // PORTED_RVA: 0x8cb1e04
        public ReadOnlyAttribute() : base(true)
        {
        }
    }
}
