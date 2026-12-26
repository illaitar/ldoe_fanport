// PORTED_CLASS: Assets.Core.Models.Generator.ObjectPriceView
namespace Assets.Core.Models.Generator
{
    public class ObjectPriceView
    {
        public string StackId { get; private set; }
        public int Amount { get; private set; }

        // PORTED_RVA: 0x5dd2de8
        public ObjectPriceView(string stackId, int amount)
        {
            StackId = stackId;
            Amount = amount;
        }
    }
}
