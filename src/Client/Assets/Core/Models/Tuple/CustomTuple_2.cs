// PORTED_CLASS: Assets.Core.Models.Tuple.CustomTuple`2
namespace Assets.Core.Models.Tuple
{
    public class CustomTuple<T1, T2>
    {
        private readonly T1 _item1;
        private readonly T2 _item2;

        // PORTED_RVA: 0x82b7504
        public T1 Item1 => _item1;

        // PORTED_RVA: 0x82b750c
        public T2 Item2 => _item2;

        // PORTED_RVA: 0x82b74c8
        public CustomTuple(T1 item1, T2 item2)
        {
            _item1 = item1;
            _item2 = item2;
        }
    }
}
