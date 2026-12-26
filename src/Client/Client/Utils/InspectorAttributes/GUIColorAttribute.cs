// PORTED_CLASS: Client.Utils.InspectorAttributes.GUIColorAttribute
namespace Client.Utils.InspectorAttributes
{
    [global::System.AttributeUsageAttribute((global::System.AttributeTargets)(448))]
    public sealed class GUIColorAttribute : global::Client.Utils.InspectorAttributes.InspectorAttribute
    {
        // PORTED_RVA: 0x48e568c
        public global::UnityEngine.Color Color { get; }

        // PORTED_RVA: 0x48e5698
        public GUIColorAttribute(float r, float g, float b, float a = 1f)
        {
            Color = new global::UnityEngine.Color(r, g, b, a);
        }
    }
}
