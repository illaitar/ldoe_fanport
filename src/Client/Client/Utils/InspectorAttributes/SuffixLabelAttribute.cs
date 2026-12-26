// PORTED_CLASS: Client.Utils.InspectorAttributes.SuffixLabelAttribute
namespace Client.Utils.InspectorAttributes
{
    public sealed class SuffixLabelAttribute : global::Client.Utils.InspectorAttributes.InspectorAttribute
    {
        // PORTED_RVA: 0x48e5550
        public string Label { get; }

        // PORTED_RVA: 0x48e5558
        public SuffixLabelAttribute(string label)
        {
            Label = label;
        }
    }
}
