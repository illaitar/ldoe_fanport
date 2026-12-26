// PORTED_CLASS: Client.Utils.InspectorAttributes.OnInspectorGUIAttribute
namespace Client.Utils.InspectorAttributes
{
    [global::System.AttributeUsageAttribute((global::System.AttributeTargets)(448))]
    public sealed class OnInspectorGUIAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x48e546c
        public string Action { get; }

        // PORTED_RVA: 0x48e5474
        public bool Append { get; }

        // PORTED_RVA: 0x48e547c
        public OnInspectorGUIAttribute(string action, bool append = true)
        {
            Action = action;
            Append = append;
        }
    }
}
