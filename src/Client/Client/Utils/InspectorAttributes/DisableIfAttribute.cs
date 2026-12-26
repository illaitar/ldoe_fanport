// PORTED_CLASS: Client.Utils.InspectorAttributes.DisableIfAttribute
namespace Client.Utils.InspectorAttributes
{
    public sealed class DisableIfAttribute : global::Client.Utils.InspectorAttributes.ConditionAttribute
    {
        // PORTED_RVA: 0x48e53c0
        public DisableIfAttribute(string condition, object value = default)
            : base(condition, value)
        {
        }
    }
}
