// PORTED_CLASS: Models.Entities.ShowerEntity
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Static;
using Models.Model.BoolModel;
using Models.Model.CharacterDescription;
using Models.Model.Int;
using Models.Model.Transform;

namespace Models.Entities
{
    public class ShowerEntity : Entity<IEntityDescription>, IShowerEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        // PORTED_RVA: 0x8c2c22c
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c2c234
        public ITransformModel Transform { get; }

        // PORTED_RVA: 0x8c2c23c
        public IBoolModel Occupied { get; }

        // PORTED_RVA: 0x8c2c244
        public IInt OccupiedByEntityIndex { get; }

        // PORTED_RVA: 0x8c2bcc8
        public ShowerEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var references = context.References;
            var characters = references.Get<ICharacterDescription>("characters");
            var resources = references.Get<IResourceDescription>("resources");
            var healthDescription = resources.Get<IStaticResourceDescription>("health");

            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));
            Transform = AddProperty(new TransformModel("t", this));
            Occupied = AddProperty(new BoolModel("occupied", this));
            OccupiedByEntityIndex = AddProperty(new Int("occupied_by_entity_index", this));
            AddProperty(new StaticResource("h", this, healthDescription));
        }
    }
}
