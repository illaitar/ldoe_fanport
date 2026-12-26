// PORTED_CLASS: Assets.Core.Extensions.PooledSet`1
#pragma warning disable 0414
namespace Assets.Core.Extensions
{
    public ref struct PooledSet<T>
    {
        private readonly global::System.Collections.Generic.HashSet<T> _set;
        private bool _disposed;

        // PORTED_RVA: 0x7701710
        public global::System.Collections.Generic.HashSet<T> Set
        {
            get => _set;
        }

        // PORTED_RVA: 0x7701718
        private PooledSet(global::System.Collections.Generic.HashSet<T> set)
        {
            _set = set;
            _disposed = false;
        }

        // PORTED_RVA: 0x7701724
        public static global::Assets.Core.Extensions.PooledSet<T> Get()
        {
            return new global::Assets.Core.Extensions.PooledSet<T>(global::UnityEngine.Pool.HashSetPool<T>.Get());
        }

        // PORTED_RVA: 0x77017b0
        public void Add(T item)
        {
            ValidateDisposed();
            _set.Add(item);
        }

        // PORTED_RVA: 0x7701818
        public bool Remove(T item)
        {
            ValidateDisposed();
            return _set.Remove(item);
        }

        // PORTED_RVA: 0x7701880
        public bool Contains(T item)
        {
            ValidateDisposed();
            return _set.Contains(item);
        }

        // PORTED_RVA: 0x77018e8
        public void Dispose()
        {
            ValidateDisposed();
            global::UnityEngine.Pool.HashSetPool<T>.Release(_set);
            _disposed = true;
        }

        // PORTED_RVA: 0x770198c
        [global::System.Diagnostics.Conditional("LDOE_DEVELOP")]
        private void ValidateDisposed()
        {
        }
    }
}
