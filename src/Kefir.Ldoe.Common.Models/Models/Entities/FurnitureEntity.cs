// PORTED_CLASS: Models.Entities.FurnitureEntity
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Models.Model.BoolModel;
using Models.Model.CharacterDescription;
using Models.Model.FurnitureDescription;
using Models.Model.Int;
using Models.Model.Int2Model;
using Models.Model.Transform;
using Models.Model.UseSlots;

namespace Models.Entities
{
    public class FurnitureEntity : Entity<IEntityDescription>, IFurnitureEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        // PORTED_RVA: 0x8c26298
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c262a0
        public ITransformModel Transform { get; }

        // PORTED_RVA: 0x8c262a8
        public ISelectedModel<IFurnitureDescription> Furniture { get; }

        // PORTED_RVA: 0x8c262b0
        public IInt2Model BuilderGridPosition { get; }

        // PORTED_RVA: 0x8c262b8
        public IInt FurnitureState { get; }

        // PORTED_RVA: 0x8c262c0
        public ISelectedModel<IFurnitureDescription> FurnitureSlot { get; }

        // PORTED_RVA: 0x8c262c8
        public IInt FurnitureSlotState { get; }

        // PORTED_RVA: 0x8c262d0
        public IUseSlots FurnitureUseSlots { get; }

        // PORTED_RVA: 0x8c262d8
        public IBoolModel RemoveFlag { get; }

        // PORTED_RVA: 0x8c25c34
        public FurnitureEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var references = context.References;
            var characters = references.Get<ICharacterDescription>("characters");
            var furniture = references.Get<IFurnitureDescription>("furniture");

            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));
            Transform = AddProperty(new TransformModel("t", this));
            Furniture = AddProperty(new SelectedModel<IFurnitureDescription>("furniture", this, furniture));
            BuilderGridPosition = AddProperty(new Int2Model("builder_grid_position", this));
            FurnitureState = AddProperty(new Int("furniture_state", this));
            FurnitureSlot = AddProperty(new SelectedModel<IFurnitureDescription>("furniture_slot", this, furniture));
            FurnitureSlotState = AddProperty(new Int("furniture_slot_state", this));
            FurnitureUseSlots = AddProperty(new UseSlots("furniture_use_slots", this));
            RemoveFlag = AddProperty(new BoolModel("remove_flag", this));
        }
    }
}
