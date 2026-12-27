// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.PushNotificationsInitParameterDescription
namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public sealed class PushNotificationsInitParameterDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsEventParameterDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x58c63b4
        public PushNotificationsInitParameterDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x58c63bc
        public async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<string, object>> GetAsync(global::Assets.Core.Manager.GameManager manager)
        {
            if (manager?.NotificationsManager?.NotificationsPermissionGrantedAwaiter == null)
            {
                return new global::System.ValueTuple<string, object>(Id, "client_false");
            }
            bool granted = await manager.NotificationsManager.NotificationsPermissionGrantedAwaiter;
            return new global::System.ValueTuple<string, object>(Id, granted ? "client_true" : "client_false");
        }
    }
}
