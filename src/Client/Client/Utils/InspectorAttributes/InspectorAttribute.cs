// PORTED_CLASS: Client.Utils.InspectorAttributes.InspectorAttribute
namespace Client.Utils.InspectorAttributes
{
    [global::System.AttributeUsageAttribute((global::System.AttributeTargets)(384), AllowMultiple = false)]
    public abstract class InspectorAttribute : global::UnityEngine.PropertyAttribute
    {
        // PORTED_RVA: 0x48e5398
        protected InspectorAttribute()
        {
            order = -100;
        }
    }
}
