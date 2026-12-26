// PORTED_CLASS: Extensions.CollectionsValue
namespace Extensions
{
    public class CollectionsValue
    {
        public IntCollectionValue IntCollectionValue;
        public LongCollectionValue LongCollectionValue;
        public FloatCollectionValue FloatCollectionValue;
        public DoubleCollectionValue DoubleCollectionValue;
        public BoolCollectionValue BoolCollectionValue;
        public StringCollectionValue StringCollectionValue;

        // PORTED_RVA: 0x60b2360
        public CollectionsValue()
        {
            IntCollectionValue = new IntCollectionValue();
            LongCollectionValue = new LongCollectionValue();
            FloatCollectionValue = new FloatCollectionValue();
            DoubleCollectionValue = new DoubleCollectionValue();
            BoolCollectionValue = new BoolCollectionValue();
            StringCollectionValue = new StringCollectionValue();
        }
    }
}
