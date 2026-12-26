// PORTED_CLASS: Client.Utils.InspectorAttributes.HideIfAttribute
namespace Client.Utils.InspectorAttributes
{
    public sealed class HideIfAttribute : global::Client.Utils.InspectorAttributes.ConditionAttribute
    {
        // PORTED_RVA: 0x48e53bc
        public HideIfAttribute(string condition, object value = default)
            : base(condition, value)
        {
        }
    }
}
