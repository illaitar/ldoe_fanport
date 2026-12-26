// PORTED_CLASS: Extensions.EmptyRaw`1
namespace Extensions
{
    public class EmptyRaw<T> : EmptyRawBase<string, T>
    {
        // PORTED_RVA: 0x867dd58
        // PORTED_RVA: 0x867dde4
        public static EmptyRaw<T> Default { get; } = new EmptyRaw<T>();

        // PORTED_RVA: 0x867ddd4
        public EmptyRaw()
        {
        }
    }
}
