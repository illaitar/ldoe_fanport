// PORTED_CLASS: Assets.Core.Any.Singleton`1
using System;

namespace Assets.Core.Any
{
    public abstract class Singleton<T> where T : Singleton<T>, new()
    {
        // PORTED_RVA: 0x7a9d958
        private static readonly Lazy<T> instance = new Lazy<T>(() => new T());

        // PORTED_RVA: 0x7a9d8a4
        public static T Instance => instance.Value;

        // PORTED_RVA: 0x7a9d950
        protected Singleton()
        {
        }
    }
}
