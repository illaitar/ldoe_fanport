// PORTED_CLASS: Framework.Legacy.Core.Value.IPrimitiveValue`1
namespace Framework.Legacy.Core.Value
{
    public interface IPrimitiveValue<T> : global::Framework.Legacy.Core.Value.IValue
    {
        T Value { get; }
    }
}
