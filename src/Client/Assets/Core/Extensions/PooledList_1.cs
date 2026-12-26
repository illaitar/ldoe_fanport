// PORTED_CLASS: Assets.Core.Extensions.PooledList`1
#pragma warning disable 0414
namespace Assets.Core.Extensions
{
    public ref struct PooledList<T>
    {
        private readonly global::System.Collections.Generic.List<T> _list;
        private bool _disposed;

        // PORTED_RVA: 0x770014c
        public global::System.Collections.Generic.List<T> List
        {
            get => _list;
        }

        // PORTED_RVA: 0x7700154
        private PooledList(global::System.Collections.Generic.List<T> list)
        {
            _list = list;
            _disposed = false;
        }

        // PORTED_RVA: 0x7700160
        public static global::Assets.Core.Extensions.PooledList<T> Get()
        {
            return new global::Assets.Core.Extensions.PooledList<T>(global::UnityEngine.Pool.ListPool<T>.Get());
        }

        // PORTED_RVA: 0x77001ec
        public void Add(T item)
        {
            ValidateDisposed();
            _list.Add(item);
        }

        // PORTED_RVA: 0x77002a0
        public void AddRange(global::System.Collections.Generic.IEnumerable<T> items)
        {
            ValidateDisposed();
            _list.AddRange(items);
        }

        // PORTED_RVA: 0x7700308
        public void Dispose()
        {
            ValidateDisposed();
            global::UnityEngine.Pool.ListPool<T>.Release(_list);
            _disposed = true;
        }

        // PORTED_RVA: 0x77003ac
        [global::System.Diagnostics.Conditional("LDOE_DEVELOP")]
        private void ValidateDisposed()
        {
        }
    }
}
