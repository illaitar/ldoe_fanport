// PORTED_CLASS: Models.Entities.RadiationBackgroundPointEntity
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Models.Model.RadiationBackground;
using Models.Model.Transform;

namespace Models.Entities
{
    public class RadiationBackgroundPointEntity : Entity<IEntityDescription>, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly ITransformModel Transform;
        private readonly ISelectedModel<IRadiationBackgroundDescription> RadiationBackground;

        // PORTED_RVA: 0x8c29ae0
        public RadiationBackgroundPointEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var references = context.References;
            var radiationBackgrounds = references.Get<IRadiationBackgroundDescription>("radiation_backgrounds");

            Transform = AddProperty(new TransformModel("t", this));
            RadiationBackground = AddProperty(new SelectedModel<IRadiationBackgroundDescription>("radiation_background", this, radiationBackgrounds));
        }
    }
}
