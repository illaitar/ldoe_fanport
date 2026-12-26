// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.ClanTournamentPointsParameterDescription
namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public class ClanTournamentPointsParameterDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsEventParameterDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x58c415c
        public ClanTournamentPointsParameterDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x58c4164
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<string, object>> GetAsync(global::Assets.Core.Manager.GameManager manager)
        {
            int points = manager.SyncGameManager.Models.Tournaments.TryGetFirstActiveTournament(manager.EntityContext.SyncUserNow, out global::LdoeClient.Models.Tournaments.TournamentMemberModelController tournament)
                ? tournament.Member.Score
                : 0;
            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, points));
        }
    }
}
