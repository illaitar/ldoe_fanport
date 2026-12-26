// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.ClanTournamentUserPlaceParameterDescription
using System.Linq;
using Assets.Core.Extensions;

namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public class ClanTournamentUserPlaceParameterDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsEventParameterDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x58c4c04
        public ClanTournamentUserPlaceParameterDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x58c4c0c
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<string, object>> GetAsync(global::Assets.Core.Manager.GameManager manager)
        {
            global::LdoeClient.Models.Clan.IClanMemberModel player = manager.SyncGameManager.Models.ClanMembersModel.Player;
            int place = manager.SyncGameManager.Models.ClanMembersModel
                .OrderByDescending(m => m.ClanMember.CoopTournamentScore)
                .IndexOfEnumerable(m => m.ClanMember.Id == player.Id, -1);
            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, place));
        }
    }
}
