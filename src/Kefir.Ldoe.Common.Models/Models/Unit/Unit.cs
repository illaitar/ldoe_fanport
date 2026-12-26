// PORTED_CLASS: Models.Unit.Unit
using System;

namespace Models.Unit
{
    public readonly struct Unit : IEquatable<Unit>
    {
        // PORTED_RVA: 0x8a884ac
        public static Unit unit => default;

        // PORTED_RVA: 0x8a88400
        public bool Equals(Unit other)
        {
            return true;
        }

        // PORTED_RVA: 0x8a88408
        public override bool Equals(object obj)
        {
            return obj is Unit;
        }

        // PORTED_RVA: 0x8a88464
        public override int GetHashCode()
        {
            return 0;
        }

        // PORTED_RVA: 0x8a8846c
        public override string ToString()
        {
            return "()";
        }
    }
}
