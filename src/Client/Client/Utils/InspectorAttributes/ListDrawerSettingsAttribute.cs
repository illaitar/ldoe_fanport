// PORTED_CLASS: Client.Utils.InspectorAttributes.ListDrawerSettingsAttribute
namespace Client.Utils.InspectorAttributes
{
    [global::System.AttributeUsageAttribute((global::System.AttributeTargets)(384))]
    public sealed class ListDrawerSettingsAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x48e5944
        public bool ShowIndexLabels { get; set; }

        // PORTED_RVA: 0x48e5954
        public string ListElementLabelName { get; set; }

        // PORTED_RVA: 0x48e5964
        public bool IsReadOnly { get; set; }

        // PORTED_RVA: 0x48e5974
        public bool ShowFoldout { get; set; } = true;

        // PORTED_RVA: 0x48e5984
        public ListDrawerSettingsAttribute()
        {
        }
    }
}
