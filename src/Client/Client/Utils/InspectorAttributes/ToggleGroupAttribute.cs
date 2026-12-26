// PORTED_CLASS: Client.Utils.InspectorAttributes.ToggleGroupAttribute
namespace Client.Utils.InspectorAttributes
{
    public sealed class ToggleGroupAttribute : global::Client.Utils.InspectorAttributes.GroupAttribute
    {
        // PORTED_RVA: 0x48e58e0
        public float Order { get; }

        // PORTED_RVA: 0x48e58e8
        public string GroupTitle { get; }

        // PORTED_RVA: 0x48e58f0
        public ToggleGroupAttribute(string toggleMemberName, float order = 0f, string groupTitle = default)
            : base(toggleMemberName)
        {
            Order = order;
            GroupTitle = groupTitle;
        }
    }
}
