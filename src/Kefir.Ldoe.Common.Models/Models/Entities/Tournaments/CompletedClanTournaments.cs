// PORTED_CLASS: Models.Entities.Tournaments.CompletedClanTournaments
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Models.Model.HybridStorageModel;

namespace Models.Entities.Tournaments
{
    public class CompletedClanTournaments : HybridStorageModel, ICompletedClanTournaments
    {
        // PORTED_RVA: 0x8c3d018
        public CompletedClanTournaments(string id, IEntity entity) : base(id, entity, (propertyId, _) => BuildCompletedClanTournamentFactory(propertyId, entity), null)
        {
        }

        // PORTED_RVA: 0x8c42c1c
        private static IProperty BuildCompletedClanTournamentFactory(string id, IEntity entity)
        {
            return new CompletedClanTournament(id, entity);
        }
    }
}
