// PORTED_CLASS: Models.Message.ConfirmTournamentRewardsMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class ConfirmTournamentRewardsMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _tournamentId = new StringProperty("tid");

        // PORTED_RVA: 0x8b1a64c
        public ConfirmTournamentRewardsMessage(string tournamentId)
            : base("confirm_tournament_rewards")
        {
            _tournamentId.Value = tournamentId;
            _data.AddProperty(_tournamentId);
        }
    }
}
