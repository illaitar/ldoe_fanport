// PORTED_CLASS: Client.Utils.InspectorAttributes.LabelWidthAttribute
namespace Client.Utils.InspectorAttributes
{
    public sealed class LabelWidthAttribute : global::Client.Utils.InspectorAttributes.InspectorAttribute
    {
        // PORTED_RVA: 0x48e5518
        public float Width { get; }

        // PORTED_RVA: 0x48e5520
        public LabelWidthAttribute(float width)
        {
            Width = width;
        }
    }
}
