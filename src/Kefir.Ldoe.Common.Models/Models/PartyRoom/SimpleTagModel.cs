// PORTED_CLASS: Models.PartyRoom.SimpleTagModel
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Models.PartyRoom
{
    public class SimpleTagModel : Model<ArrayProperty>
    {
        private readonly StringProperty _name = new StringProperty("name");
        private readonly LongProperty _index = new LongProperty("index", -1L);

        // PORTED_RVA: 0x8b16b24
        public string Name => _name.Value;

        // PORTED_RVA: 0x8b16b6c
        public long Index => _index.Value;

        // PORTED_RVA: 0x8b16bb4
        public SimpleTagModel(IEntity entity, string propertyId)
            : base(entity, new ArrayProperty(propertyId))
        {
            _data.AddProperty(_name);
            _data.AddProperty(_index);
        }

        // PORTED_RVA: 0x8b16d9c
        public void Clear()
        {
            _name.Value = string.Empty;
            _index.Value = 0L;
        }

        // PORTED_RVA: 0x8b16e28
        public string GetTag()
        {
            return string.Format("{0}{1}", _name.Value, _index.Value);
        }
    }
}
