// PORTED_CLASS: Kefir.Unity.AtlasPacker.Runtime.PackingHints
using System;

namespace Kefir.Unity.AtlasPacker.Runtime
{
    [Flags]
    public enum PackingHints
    {
        TryByArea = 1,
        TryByPerimeter = 2,
        TryByBiggerSide = 4,
        TryByWidth = 8,
        TryByHeight = 16,
        TryByPathologicalMultiplier = 32,
    }
}
