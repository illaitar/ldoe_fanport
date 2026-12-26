// PORTED_CLASS: Client.Utils.InspectorAttributes.PropertySpaceAttribute
namespace Client.Utils.InspectorAttributes
{
    [global::System.AttributeUsageAttribute((global::System.AttributeTargets)(448))]
    public sealed class PropertySpaceAttribute : global::UnityEngine.PropertyAttribute
    {
        // PORTED_RVA: 0x48e57ac
        public float SpaceBefore { get; }

        // PORTED_RVA: 0x48e57b4
        public float SpaceAfter { get; }

        // PORTED_RVA: 0x48e57bc
        public PropertySpaceAttribute(float spaceBefore = 8f, float spaceAfter = 0f)
        {
            SpaceBefore = spaceBefore;
            SpaceAfter = spaceAfter;
        }
    }
}
