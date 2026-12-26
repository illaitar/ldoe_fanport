// PORTED_CLASS: Client.Utils.InspectorAttributes.PropertyOrderAttribute
namespace Client.Utils.InspectorAttributes
{
    [global::System.AttributeUsageAttribute((global::System.AttributeTargets)(448))]
    public sealed class PropertyOrderAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x48e577c
        public int Order { get; }

        // PORTED_RVA: 0x48e5784
        public PropertyOrderAttribute(int order)
        {
            Order = order;
        }
    }
}
