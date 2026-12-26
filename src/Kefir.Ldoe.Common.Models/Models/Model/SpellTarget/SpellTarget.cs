// PORTED_CLASS: Models.Model.SpellTarget.SpellTarget
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Maths;
using Models.Model.InventoryItem;
using Models.Model.SpellTargetsSettingsDescription;
using Models.Model.Vector2Model;
using Models.Utils;

namespace Models.Model.SpellTarget
{
    public class SpellTarget : DescribedModel<ISpellTargetsSettingsDescription>, ISpellTarget, IDescribedModel<ISpellTargetsSettingsDescription>, IModel, IProperty, IIdentified, IDescribed<ISpellTargetsSettingsDescription>
    {
        private SpellTargetHandler TargetChanged;
        private readonly ByteProperty _type;
        private readonly ReferenceProperty<ISpellTargetDescription> _targetDescription;
        private readonly IntProperty _index;
        private readonly StringProperty _inventory;
        private readonly StringProperty _slot;
        private readonly ReferenceProperty<IInventoryItemDescription> _item;
        private readonly IVector2Model _point;

        // PORTED_RVA: 0x8b4cc9c
        public SpellTargetType Type => SpellTargetTypeUtils.ByteToEnum(_type.Value);

        // PORTED_RVA: 0x8b4cce8
        public int Index => _index.Value;

        // PORTED_RVA: 0x8b4cd30
        public string Inventory => _inventory.Value;

        // PORTED_RVA: 0x8b4cd78
        public string Slot => _slot.Value;

        // PORTED_RVA: 0x8b4cdc0
        public IInventoryItemDescription Item => _item.Value;

        // PORTED_RVA: 0x8b4ce08
        public Vector2D Point => _point.Value;

        // PORTED_RVA: 0x8b4c4a8
        public SpellTarget(string id, IEntity entity, ISpellTargetsSettingsDescription description)
            : base(id, entity, description)
        {
            _type = _data.AddProperty(new ByteProperty("type", SpellTargetTypeUtils.EnumToByte(SpellTargetType.Null)));
            _targetDescription = _data.AddProperty(new ReferenceProperty<ISpellTargetDescription>("target_description", entity.Context.References.Get<ISpellTargetDescription>("spell_targets")));
            _index = _data.AddProperty(new IntProperty("index", 0));
            _inventory = _data.AddProperty(new StringProperty("inventory"));
            _slot = _data.AddProperty(new StringProperty("slot"));
            _item = _data.AddProperty(new ReferenceProperty<IInventoryItemDescription>("item", entity.Context.References.Get<IInventoryItemDescription>("inventory_items")));
            _point = _data.AddProperty(new Vector2Model.Vector2Model("point", entity));
        }

        // PORTED_RVA: 0x8b4ceac
        public void SetAirTarget()
        {
            Clear();
            _type.Value = SpellTargetTypeUtils.EnumToByte(SpellTargetType.Air);
            _targetDescription.Value = _description.Air;
            CallTargetChanged();
        }

        // PORTED_RVA: 0x8b4d1fc
        public void SetUidTarget(int targetIndex)
        {
            Clear();
            _type.Value = SpellTargetTypeUtils.EnumToByte(SpellTargetType.Uid);
            _targetDescription.Value = _description.Uid;
            _index.Value = targetIndex;
            CallTargetChanged();
        }

        // PORTED_RVA: 0x8b4d36c
        public void SetInventorySlotUidTarget(int index, string inventory, string slot, IInventoryItemDescription item)
        {
            Clear();
            _type.Value = SpellTargetTypeUtils.EnumToByte(SpellTargetType.Uid);
            _targetDescription.Value = _description.InventorySlotUid;
            _index.Value = index;
            _inventory.Value = inventory;
            _slot.Value = slot;
            _item.Value = item;
            CallTargetChanged();
        }

        // PORTED_RVA: 0x8b4d558
        public void SetPointTarget(Vector2D point)
        {
            Clear();
            _type.Value = SpellTargetTypeUtils.EnumToByte(SpellTargetType.Point);
            _targetDescription.Value = _description.Point;
            _point.SetValue(point);
            CallTargetChanged();
        }

        // PORTED_RVA: 0x8b4d724
        public void SetInventorySlotPointTarget(Vector2D point, string inventory, string slot, IInventoryItemDescription item)
        {
            Clear();
            _type.Value = SpellTargetTypeUtils.EnumToByte(SpellTargetType.Uid);
            _targetDescription.Value = _description.InventorySlotUid;
            _point.SetValue(point);
            _inventory.Value = inventory;
            _slot.Value = slot;
            _item.Value = item;
            CallTargetChanged();
        }

        // PORTED_RVA: 0x8b4cfe0
        public void Clear()
        {
            _type.Value = SpellTargetTypeUtils.EnumToByte(SpellTargetType.Null);
            _targetDescription.Value = null;
            _index.Value = 0;
            _inventory.Value = null;
            _slot.Value = null;
            _item.Value = null;
            _point.SetValue(Vector2D.Zero);
            CallTargetChanged();
        }

        // PORTED_RVA: 0x8b4d1dc
        private void CallTargetChanged()
        {
            TargetChanged?.Invoke(this);
        }
    }
}
