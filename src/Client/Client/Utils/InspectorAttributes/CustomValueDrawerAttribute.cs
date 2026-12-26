// PORTED_CLASS: Client.Utils.InspectorAttributes.CustomValueDrawerAttribute
namespace Client.Utils.InspectorAttributes
{
    public sealed class CustomValueDrawerAttribute : global::Client.Utils.InspectorAttributes.InspectorAttribute
    {
        // PORTED_RVA: 0x48e56e0
        public string Action { get; }

        // PORTED_RVA: 0x48e56e8
        public CustomValueDrawerAttribute(string action)
        {
            Action = action;
        }
    }
}
