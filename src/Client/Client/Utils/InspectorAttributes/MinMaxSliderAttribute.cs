// PORTED_CLASS: Client.Utils.InspectorAttributes.MinMaxSliderAttribute
namespace Client.Utils.InspectorAttributes
{
    public sealed class MinMaxSliderAttribute : global::Client.Utils.InspectorAttributes.InspectorAttribute
    {
        // PORTED_RVA: 0x48e5590
        public float MinValue { get; }

        // PORTED_RVA: 0x48e5598
        public float MaxValue { get; }

        // PORTED_RVA: 0x48e55a0
        public bool ShowFields { get; }

        // PORTED_RVA: 0x48e55a8
        public MinMaxSliderAttribute(float minValue, float maxValue, bool showFields = false)
        {
            MinValue = minValue;
            MaxValue = maxValue;
            ShowFields = showFields;
        }
    }
}
