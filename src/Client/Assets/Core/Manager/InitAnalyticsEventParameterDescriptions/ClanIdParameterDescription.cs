// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.ClanIdParameterDescription
namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public class ClanIdParameterDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsEventParameterDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        private global::Assets.Core.Manager.GameManager _manager;

        // PORTED_RVA: 0x58c363c
        public ClanIdParameterDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x58c3644
        public async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<string, object>> GetAsync(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
            if (!ClanIdExists())
            {
                await global::Assets.Core.Extensions.AsyncExtensions.WaitForConditionAsync(ClanIdExists);
            }

            return new global::System.ValueTuple<string, object>(Id, _manager.SyncGameManager.Models.UserModel.ClanId);
        }

        // PORTED_RVA: 0x58c372c
        private bool ClanIdExists()
        {
            return !string.IsNullOrEmpty(_manager.SyncGameManager.Models.UserModel.ClanId);
        }
    }
}
