// PORTED_CLASS: Client.Utils.InspectorAttributes.ConditionAttribute
namespace Client.Utils.InspectorAttributes
{
    [global::System.AttributeUsageAttribute((global::System.AttributeTargets)(448), AllowMultiple = true)]
    public abstract class ConditionAttribute : global::Client.Utils.InspectorAttributes.InspectorAttribute
    {
        // PORTED_RVA: 0x48e533c
        public string Condition { get; }

        // PORTED_RVA: 0x48e5344
        public object Value { get; }

        // PORTED_RVA: 0x48e534c
        protected ConditionAttribute(string condition, object value)
        {
            Condition = condition;
            Value = value;
        }
    }
}
