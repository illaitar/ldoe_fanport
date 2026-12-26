// PORTED_CLASS: Assets.Core.Models.Tuple.CustomTuple`3
namespace Assets.Core.Models.Tuple
{
    public class CustomTuple<T1, T2, T3>
    {
        private readonly T1 _item1;
        private readonly T2 _item2;
        private readonly T3 _item3;

        // PORTED_RVA: 0x82b7980
        public T1 Item1 => _item1;

        // PORTED_RVA: 0x82b7988
        public T2 Item2 => _item2;

        // PORTED_RVA: 0x82b7990
        public T3 Item3 => _item3;

        // PORTED_RVA: 0x82b7934
        public CustomTuple(T1 item1, T2 item2, T3 item3)
        {
            _item1 = item1;
            _item2 = item2;
            _item3 = item3;
        }
    }
}
