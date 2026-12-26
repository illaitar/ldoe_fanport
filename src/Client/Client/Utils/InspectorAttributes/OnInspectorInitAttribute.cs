// PORTED_CLASS: Client.Utils.InspectorAttributes.OnInspectorInitAttribute
namespace Client.Utils.InspectorAttributes
{
    [global::System.AttributeUsageAttribute((global::System.AttributeTargets)(448))]
    public sealed class OnInspectorInitAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x48e5434
        public string Action { get; }

        // PORTED_RVA: 0x48e543c
        public OnInspectorInitAttribute(string action)
        {
            Action = action;
        }
    }
}
