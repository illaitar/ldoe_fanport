// PORTED_CLASS: Client.Sync.Models.SyncCompletedClanTournamentsModel
using System;
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Ratings;
using Models.Model.Ratings.History;

namespace Client.Sync.Models
{
    public class SyncCompletedClanTournamentsModel : ISyncCompletedTournamentsModel
    {
        // PORTED_RVA: 0x89212d4
        // PORTED_RVA: 0x8921384
        public event Action<ValueTuple<string, string, TournamentMemberAwardState, int>> TournamentCompleted;

        // PORTED_RVA: 0x8921434
        // PORTED_RVA: 0x89214e4
        public event Action<ValueTuple<string, string, TournamentMemberAwardState, int>> AdminTournamentCompleted;

        // PORTED_RVA: 0x8921594
        public void OnTournamentCompleted(IValue value)
        {
            TournamentCompleted?.Invoke(new ValueTuple<string, string, TournamentMemberAwardState, int>(
                value[1].AsString(),
                value[2].AsString(),
                (TournamentMemberAwardState)value[3].AsInt(),
                value[4].AsInt()));
        }

        // PORTED_RVA: 0x8921978
        public void OnAdminTournamentCompleted(IValue value)
        {
            AdminTournamentCompleted?.Invoke(new ValueTuple<string, string, TournamentMemberAwardState, int>(
                value[1].AsString(),
                value[2].AsString(),
                (TournamentMemberAwardState)value[3].AsInt(),
                value[4].AsInt()));
        }

        // PORTED_RVA: 0x8921d5c
        public SyncCompletedClanTournamentsModel()
        {
        }
    }
}
