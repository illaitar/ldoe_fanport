// PORTED_CLASS: Client.Utils.InspectorAttributes.TableListAttribute
namespace Client.Utils.InspectorAttributes
{
    [global::System.AttributeUsageAttribute((global::System.AttributeTargets)(384))]
    public sealed class TableListAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x48e5994
        public bool ShowIndexLabels { get; set; }

        // PORTED_RVA: 0x48e59a4
        public bool AlwaysExpanded { get; set; }

        // PORTED_RVA: 0x48e59b4
        public TableListAttribute()
        {
        }
    }
}
