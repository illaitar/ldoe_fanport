// PORTED_CLASS: Client.Utils.InspectorAttributes.TitleAttribute
namespace Client.Utils.InspectorAttributes
{
    [global::System.AttributeUsageAttribute((global::System.AttributeTargets)(256), AllowMultiple = true)]
    public sealed class TitleAttribute : global::UnityEngine.PropertyAttribute
    {
        // PORTED_RVA: 0x48e5a1c
        public string Title { get; }

        // PORTED_RVA: 0x48e5a24
        public string Subtitle { get; }

        // PORTED_RVA: 0x48e5a2c
        public bool HorizontalLine { get; }

        // PORTED_RVA: 0x48e5a34
        public TitleAttribute(string title, string subtitle = default, bool horizontalLine = true)
        {
            Title = title;
            Subtitle = subtitle;
            HorizontalLine = horizontalLine;
        }
    }
}
