// PORTED_CLASS: Framework.Legacy.Core.Value.SingleValue`1
namespace Framework.Legacy.Core.Value
{
    public abstract class SingleValue<T> : PrimitiveValue<T>
    {
        // PORTED_RVA: 0x7a9cb2c
        protected SingleValue(T value)
            : base(value)
        {
        }

        // PORTED_RVA: 0x7a9cb3c
        public override bool Equals(object obj)
        {
            IPrimitiveValue<T> other = obj as IPrimitiveValue<T>;
            return other != null && _value.Equals(other.Value);
        }

        // PORTED_RVA: 0x7a9cc68
        public override int GetHashCode()
        {
            return _value.GetHashCode();
        }
    }
}
