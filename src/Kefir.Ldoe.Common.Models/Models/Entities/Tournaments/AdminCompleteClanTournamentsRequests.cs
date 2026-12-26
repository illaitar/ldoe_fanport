// PORTED_CLASS: Models.Entities.Tournaments.AdminCompleteClanTournamentsRequests
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Models.Model.HybridStorageModel;

namespace Models.Entities.Tournaments
{
    public class AdminCompleteClanTournamentsRequests : HybridStorageModel, IAdminCompletedClanTournamentsRequests
    {
        // PORTED_RVA: 0x8c3d654
        public AdminCompleteClanTournamentsRequests(IEntity entity) : base("admin_complete_clan_tournaments_requests", entity, (id, _) => BuildPropertyFacProperty(id, entity), null)
        {
        }

        // PORTED_RVA: 0x8c429a0
        private static IProperty BuildPropertyFacProperty(string id, IEntity entity)
        {
            return new AdminCompleteClanTournamentRequest(id, entity);
        }
    }
}
