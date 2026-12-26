// PORTED_CLASS: Models.References.ClientGameReferences
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Factories;
using Framework.Legacy.Core.References;
using Framework.Legacy.Core.Value;
using Models.Model.ClientParserDescription;
using Models.Model.Ratings.Description;

namespace Models.References
{
    public class ClientGameReferences : GameReferences, IReferences
    {
        private readonly IReadOnlyCollection<IClientParserDescription> ClientParsers;
        private readonly IReadOnlyCollection<ClientTournamentRule> ClientTournamentRules;

        // PORTED_RVA: 0x8af9f38
        public ClientGameReferences(IFactories factories, IValue value, string version)
            : base(factories, value, version)
        {
            ClientParsers = AddReference<IClientParserDescription>("client_parsers", value);
            ClientTournamentRules = AddReference<ClientTournamentRule>("tournaments_client", value);
        }
    }
}
