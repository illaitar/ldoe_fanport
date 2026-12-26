// PORTED_CLASS: Models.Entities.Tournaments.CompletedClanTournament
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Models.Model.HybridStorageModel;

namespace Models.Entities.Tournaments
{
    public class CompletedClanTournament : HybridStorageModel
    {
        private readonly IntProperty _place = new IntProperty("p", 0);
        private readonly IntProperty _state = new IntProperty("s", 0);
        private readonly IntProperty _version = new IntProperty("v", 0);

        // PORTED_RVA: 0x8c42a18
        public CompletedClanTournament(string id, IEntity entity) : base(id, entity, null, null)
        {
            _data.AddProperty(_place);
            _data.AddProperty(_state);
            _data.AddProperty(_version);
        }
    }
}
