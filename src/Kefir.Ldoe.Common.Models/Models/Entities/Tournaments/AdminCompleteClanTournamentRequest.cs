// PORTED_CLASS: Models.Entities.Tournaments.AdminCompleteClanTournamentRequest
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Models.Model.HybridStorageModel;

namespace Models.Entities.Tournaments
{
    public class AdminCompleteClanTournamentRequest : HybridStorageModel, IProperty, IIdentified
    {
        private readonly IntProperty _place = new IntProperty("p", 0);
        private readonly IntProperty _version = new IntProperty("v", 0);
        private readonly StringProperty _tournamentId = new StringProperty("tid");
        private readonly IntProperty _state = new IntProperty("s", 0);

        // PORTED_RVA: 0x8c426c4
        public AdminCompleteClanTournamentRequest(string id, IEntity entity) : base(id, entity, null, null)
        {
            AddProperties();
        }

        // PORTED_RVA: 0x8c4285c
        private void AddProperties()
        {
            _data.AddProperty(_place);
            _data.AddProperty(_version);
            _data.AddProperty(_tournamentId);
            _data.AddProperty(_state);
        }
    }
}
