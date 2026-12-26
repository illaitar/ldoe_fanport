// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.KefirIdParameterDescription
namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public sealed class KefirIdParameterDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsEventParameterDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x58c5f2c
        public KefirIdParameterDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x58c5f34
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<string, object>> GetAsync(global::Assets.Core.Manager.GameManager manager)
        {
            string kefirId = manager.GameSessionManager.CurrentSession.Identity.KefirId ?? string.Empty;
            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, kefirId));
        }
    }
}
