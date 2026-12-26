// PORTED_CLASS: UIToolkit.Library.Tweens.ElementNameAttribute
using System;
using UnityEngine;

namespace UIToolkit.Library.Tweens
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class ElementNameAttribute : PropertyAttribute
    {
        // PORTED_RVA: 0x8c62084
        public ElementNameAttribute()
        {
        }
    }
}
