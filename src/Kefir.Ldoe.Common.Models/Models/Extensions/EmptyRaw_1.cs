// PORTED_CLASS: Models.Extensions.EmptyRaw`1
namespace Models.Extensions
{
    public class EmptyRaw<T> : EmptyRawBase<string, T>
    {
        // PORTED_RVA: 0x867e1e4
        public static EmptyRaw<T> Default { get; } = new EmptyRaw<T>();

        // PORTED_RVA: 0x867e260
        public EmptyRaw()
        {
        }
    }
}
