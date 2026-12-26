// PORTED_CLASS: Models.Entities.BikeEntity
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.String;
using Models.Model.BoolModel;
using Models.Model.CharacterDescription;
using Models.Model.LocationTriggers;
using Models.Model.Transform;

namespace Models.Entities
{
    public class BikeEntity : Entity<IEntityDescription>, IBikeEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly IBoolModel RemoveFlag;
        private readonly LocationTriggersModel LocationTriggers;

        // PORTED_RVA: 0x8c1e790
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c1e798
        public ITransformModel Transform { get; }

        // PORTED_RVA: 0x8c1e7a0
        public IString Owner { get; }

        // PORTED_RVA: 0x8c1e7a8
        public IString Skin { get; }

        // PORTED_RVA: 0x8c1e16c
        public BikeEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var references = context.References;
            var characters = references.Get<ICharacterDescription>("characters");
            var strings = references.Get<IStringDescription>("strings");
            var skinIdDescription = strings["skin_id"];
            var entityIdDescription = strings["entity_id"];

            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));
            Transform = AddProperty(new TransformModel("t", this));
            Owner = AddProperty(new String("owner", this, entityIdDescription));
            Skin = AddProperty(new String("skin", this, skinIdDescription));
            RemoveFlag = AddProperty(new BoolModel("remove_flag", this));
            LocationTriggers = AddProperty(new LocationTriggersModel("location_triggers", this));
        }
    }
}
