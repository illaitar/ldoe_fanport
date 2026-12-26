// PORTED_CLASS: Client.Utils.InspectorAttributes.RequiredAttribute
namespace Client.Utils.InspectorAttributes
{
    public sealed class RequiredAttribute : global::Client.Utils.InspectorAttributes.InspectorAttribute
    {
        // PORTED_RVA: 0x48e59c4
        public global::Client.Utils.InspectorAttributes.InfoMessageType MessageType { get; }

        // PORTED_RVA: 0x48e59cc
        public RequiredAttribute(global::Client.Utils.InspectorAttributes.InfoMessageType messageType = (global::Client.Utils.InspectorAttributes.InfoMessageType)(3))
        {
            MessageType = messageType;
        }
    }
}
