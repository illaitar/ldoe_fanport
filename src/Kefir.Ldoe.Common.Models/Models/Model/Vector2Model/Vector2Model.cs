// PORTED_CLASS: Models.Model.Vector2Model.Vector2Model
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Maths;

namespace Models.Model.Vector2Model
{
    public class Vector2Model : Model<ArrayProperty>, IVector2Model, IModel, IProperty, IIdentified
    {
        private readonly FloatProperty _xProperty;
        private readonly FloatProperty _yProperty;
        private Vector2D _value;

        // PORTED_RVA: 0x8b30718
        // PORTED_RVA: 0x8b307b4
        public event Vector2ModelHandler ValueChanged;

        // PORTED_RVA: 0x8b30a90
        public Vector2D Value => _value;

        // PORTED_RVA: 0x8b30850
        public Vector2Model(string id, IEntity entity)
            : base(entity, new ArrayProperty(id))
        {
            _xProperty = _data.AddProperty(new FloatProperty("x", 0f));
            _yProperty = _data.AddProperty(new FloatProperty("y", 0f));
            _value = new Vector2D(_xProperty.Value, _yProperty.Value);
            _data.Updated += OnDataUpdated;
        }

        // PORTED_RVA: 0x8b30a98
        public void SetValue(Vector2D value)
        {
            SetValue(value.x, value.y);
        }

        // PORTED_RVA: 0x8b30a9c
        public void SetValue(float x, float y)
        {
            Vector2D oldValue = _value;
            _xProperty.Value = x;
            _yProperty.Value = y;
            _value = new Vector2D(x, y);
            CallValueChanged(oldValue.x, oldValue.y, x, y);
        }

        // PORTED_RVA: 0x8b30b7c
        private void OnDataUpdated()
        {
            Vector2D oldValue = _value;
            _value = new Vector2D(_xProperty.Value, _yProperty.Value);
            CallValueChanged(oldValue.x, oldValue.y, _value.x, _value.y);
        }

        // PORTED_RVA: 0x8b30b60
        private void CallValueChanged(float oldX, float oldY, float newX, float newY)
        {
            ValueChanged?.Invoke(oldX, oldY, newX, newY);
        }
    }
}
