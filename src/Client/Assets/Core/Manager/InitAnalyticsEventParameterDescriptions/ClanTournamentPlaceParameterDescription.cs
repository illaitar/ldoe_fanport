// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.ClanTournamentPlaceParameterDescription
namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public class ClanTournamentPlaceParameterDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsEventParameterDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x58c3fb8
        public ClanTournamentPlaceParameterDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x58c3fc0
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<string, object>> GetAsync(global::Assets.Core.Manager.GameManager manager)
        {
            int place = manager.SyncGameManager.Models.Tournaments.TryGetFirstActiveTournament(manager.EntityContext.SyncUserNow, out global::LdoeClient.Models.Tournaments.TournamentMemberModelController tournament)
                ? tournament.Member.AwardPlace
                : -1;
            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, place));
        }
    }
}
