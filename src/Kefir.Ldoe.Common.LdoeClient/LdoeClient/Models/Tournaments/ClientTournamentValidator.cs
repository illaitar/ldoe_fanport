// PORTED_CLASS: LdoeClient.Models.Tournaments.ClientTournamentValidator
using System.Collections.Generic;

namespace LdoeClient.Models.Tournaments
{
    public class ClientTournamentValidator : IBackwardsCompatibilityTournamentValidator
    {
        private readonly HashSet<string> _clientTournamentRules;

        // PORTED_RVA: 0x8956968
        public ClientTournamentValidator(HashSet<string> clientTournamentRules)
        {
            _clientTournamentRules = clientTournamentRules;
        }

        // PORTED_RVA: 0x8956998
        public bool IsValid(string tournamentRuleId)
        {
            return _clientTournamentRules.Contains(tournamentRuleId);
        }
    }
}
