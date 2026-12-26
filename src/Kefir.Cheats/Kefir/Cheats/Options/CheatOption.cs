// PORTED_CLASS: Kefir.Cheats.Options.CheatOption
using System;

namespace Kefir.Cheats.Options
{
    public sealed class CheatOption
    {
        private readonly Delegate _typedGetter;
        private readonly Func<object> _boxedGetter;

        // PORTED_RVA: 0x88a9674
        public string Id { get; }

        // PORTED_RVA: 0x88a967c
        public object GetBoxedValue()
        {
            if (_boxedGetter != null)
            {
                return _boxedGetter();
            }

            throw new InvalidOperationException("Cheat option '" + Id + "' has no value.");
        }

        // PORTED_RVA: 0x65ce79c
        public T GetValue<T>()
        {
            if (_typedGetter is Func<T> func)
            {
                return func();
            }

            return (T)GetBoxedValue();
        }
    }
}
