// PORTED_CLASS: Client.Utils.InspectorAttributes.GroupAttribute
namespace Client.Utils.InspectorAttributes
{
    [global::System.AttributeUsageAttribute((global::System.AttributeTargets)(448))]
    public abstract class GroupAttribute : global::System.Attribute
    {
        // PORTED_RVA: 0x48e57e8
        public string GroupName { get; }

        // PORTED_RVA: 0x48e57f0
        protected GroupAttribute(string groupName)
        {
            GroupName = groupName;
        }
    }
}
