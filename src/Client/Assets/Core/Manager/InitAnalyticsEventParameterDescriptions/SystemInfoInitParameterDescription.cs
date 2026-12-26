// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.SystemInfoInitParameterDescription
using Extensions;

namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public sealed class SystemInfoInitParameterDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsEventParameterDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        private readonly string _key;

        // PORTED_RVA: 0x58c6a90
        public SystemInfoInitParameterDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _key = descrNode.GetString("key", "");
        }

        // PORTED_RVA: 0x58c6b30
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<string, object>> GetAsync(global::Assets.Core.Manager.GameManager _)
        {
            object value;
            if (_key == "graphics_device_vendor")
            {
                value = global::UnityEngine.SystemInfo.graphicsDeviceVendor;
            }
            else if (_key == "graphics_device_name")
            {
                value = global::UnityEngine.SystemInfo.graphicsDeviceName;
            }
            else if (_key == "system_memory_size")
            {
                value = global::UnityEngine.SystemInfo.systemMemorySize;
            }
            else if (_key == "open_gles_valid")
            {
                value = global::Assets.Core.Manager.SystemRequirementHelper.OpenGLESValidate() ? "true" : "false";
            }
            else if (_key == "device_model")
            {
                value = global::UnityEngine.SystemInfo.deviceModel;
            }
            else
            {
                throw new global::System.ArgumentOutOfRangeException();
            }

            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, value));
        }
    }
}
