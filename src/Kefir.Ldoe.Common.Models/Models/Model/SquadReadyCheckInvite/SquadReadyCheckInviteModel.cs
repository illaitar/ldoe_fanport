// PORTED_CLASS: Models.Model.SquadReadyCheckInvite.SquadReadyCheckInviteModel
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Model.SquadLocationDescription;

namespace Models.Model.SquadReadyCheckInvite
{
    public class SquadReadyCheckInviteModel : Framework.Legacy.Ecs.Model.Model, ISquadReadyCheckInviteModel, IModel, IProperty, IIdentified
    {
        private readonly StringProperty _tagName;
        private readonly LongProperty _tagIndex;
        private readonly ReferenceProperty<ISquadLocationDescription> _location;
        private readonly LongProperty _overTs;

        // PORTED_RVA: 0x8b45538
        public string TagName => _tagName.Value;

        // PORTED_RVA: 0x8b45580
        public long TagIndex => _tagIndex.Value;

        // PORTED_RVA: 0x8b455c8
        public ISquadLocationDescription Location => _location.Value;

        // PORTED_RVA: 0x8b45610
        public long OverTs => _overTs.Value;

        // PORTED_RVA: 0x8b45658
        public bool IsInvited => _location.Value != null;

        // PORTED_RVA: 0x8b450d0
        public SquadReadyCheckInviteModel(string id, IEntity entity)
            : base(id, entity)
        {
            _tagName = _data.AddProperty(new StringProperty("tag_name"));
            _tagIndex = _data.AddProperty(new LongProperty("tag_index", 0L));
            _location = _data.AddProperty(new ReferenceProperty<ISquadLocationDescription>("location", entity.Context.References.Get<ISquadLocationDescription>("squad_locations")));
            _overTs = _data.AddProperty(new LongProperty("over_ts", 0L));
        }
    }
}
