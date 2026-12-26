// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.ClanTournamentRoomIdParameterDescription
namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public class ClanTournamentRoomIdParameterDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsEventParameterDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x58c42fc
        public ClanTournamentRoomIdParameterDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x58c4304
        public async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<string, object>> GetAsync(global::Assets.Core.Manager.GameManager manager)
        {
            await global::Assets.Core.Extensions.AsyncExtensions.WaitForConditionAsync(() => ClanIdExists(manager));
            if (manager.SyncGameManager.Models.Tournaments.TryGetFirstActiveTournament(manager.EntityContext.SyncUserNow, out global::LdoeClient.Models.Tournaments.TournamentMemberModelController tournament))
            {
                string ratingTableId = string.IsNullOrEmpty(tournament.Member.RatingTableId) ? string.Empty : tournament.Member.RatingTableId;
                return new global::System.ValueTuple<string, object>(Id, ratingTableId);
            }

            return new global::System.ValueTuple<string, object>(Id, string.Empty);
        }

        // PORTED_RVA: 0x58c43ec
        private bool ClanIdExists(global::Assets.Core.Manager.GameManager manager)
        {
            return !string.IsNullOrEmpty(manager.SyncGameManager.Models.UserModel.ClanId);
        }
    }
}
