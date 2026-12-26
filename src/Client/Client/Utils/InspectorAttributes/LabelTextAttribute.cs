// PORTED_CLASS: Client.Utils.InspectorAttributes.LabelTextAttribute
namespace Client.Utils.InspectorAttributes
{
    public sealed class LabelTextAttribute : global::Client.Utils.InspectorAttributes.InspectorAttribute
    {
        // PORTED_RVA: 0x48e54d8
        public string Text { get; }

        // PORTED_RVA: 0x48e54e0
        public LabelTextAttribute(string text)
        {
            Text = text;
        }
    }
}
