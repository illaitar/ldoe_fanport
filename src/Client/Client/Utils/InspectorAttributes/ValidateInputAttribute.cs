// PORTED_CLASS: Client.Utils.InspectorAttributes.ValidateInputAttribute
namespace Client.Utils.InspectorAttributes
{
    public sealed class ValidateInputAttribute : global::Client.Utils.InspectorAttributes.InspectorAttribute
    {
        // PORTED_RVA: 0x48e5720
        public string Condition { get; }

        // PORTED_RVA: 0x48e5728
        public string DefaultMessage { get; }

        // PORTED_RVA: 0x48e5730
        public ValidateInputAttribute(string condition, string defaultMessage = default)
        {
            Condition = condition;
            DefaultMessage = defaultMessage;
        }
    }
}
