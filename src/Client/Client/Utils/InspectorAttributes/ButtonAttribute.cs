// PORTED_CLASS: Client.Utils.InspectorAttributes.ButtonAttribute
namespace Client.Utils.InspectorAttributes
{
    [global::System.AttributeUsageAttribute((global::System.AttributeTargets)(64))]
    public sealed class ButtonAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x48e53cc
        public string Name { get; set; }

        // PORTED_RVA: 0x48e53dc
        public ButtonAttribute()
        {
        }

        // PORTED_RVA: 0x48e53e4
        public ButtonAttribute(string name)
        {
            Name = name;
        }
    }
}
