// PORTED_CLASS: Client.Utils.InspectorAttributes.ShowIfAttribute
namespace Client.Utils.InspectorAttributes
{
    public sealed class ShowIfAttribute : global::Client.Utils.InspectorAttributes.ConditionAttribute
    {
        // PORTED_RVA: 0x48e53b8
        public ShowIfAttribute(string condition, object value = default)
            : base(condition, value)
        {
        }
    }
}
