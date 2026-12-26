// PORTED_CLASS: Models.Entities.PartyRoom.PartyBattleModel
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Models.Model.HybridStorageModel;

namespace Models.Entities.PartyRoom
{
    public class PartyBattleModel : HybridStorageModel
    {
        private readonly StringProperty _destination = new StringProperty("d");
        private readonly StringProperty _cluster = new StringProperty("c");
        private readonly StringProperty _location = new StringProperty("l");
        private readonly ByteProperty _battleType = new ByteProperty("t");

        // PORTED_RVA: 0x8c42c94
        public PartyBattleModel(string id, IEntity entity)
            : base(id, entity)
        {
            AddProperties();
        }

        // PORTED_RVA: 0x8c42f60
        public void ClearBattle()
        {
            _destination.Value = string.Empty;
            _cluster.Value = string.Empty;
            _location.Value = string.Empty;
            _battleType.Value = 0;
        }

        // PORTED_RVA: 0x8c42e24
        private void AddProperties()
        {
            _data.AddProperty(_destination);
            _data.AddProperty(_cluster);
            _data.AddProperty(_location);
            _data.AddProperty(_battleType);
        }
    }
}
