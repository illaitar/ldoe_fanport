// PORTED_CLASS: Models.Model.Transform.TransformModel
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Maths;
using Models.Model.Vector2Model;

namespace Models.Model.Transform
{
    public class TransformModel : Model<ArrayProperty>, ITransformModel, IModel, IProperty, IIdentified
    {
        private readonly IVector2Model _position;
        private readonly FloatProperty _rotationProperty;

        // PORTED_RVA: 0x8b32920
        // PORTED_RVA: 0x8b329bc
        public event TransformModelPositionHandler PositionChanged;

        // PORTED_RVA: 0x8b32a58
        // PORTED_RVA: 0x8b32af4
        public event TransformModelRotationHandler RotationChanged;

        // PORTED_RVA: 0x8b32e90
        public Vector2D Position => _position.Value;

        // PORTED_RVA: 0x8b32f34
        public float Rotation => _rotationProperty.Value;

        // PORTED_RVA: 0x8b32b90
        public TransformModel(string id, IEntity entity)
            : base(entity, new ArrayProperty(id))
        {
            _position = _data.AddProperty(new Vector2Model.Vector2Model("position", entity));
            _rotationProperty = _data.AddProperty(new FloatProperty("rotation", 0f));
            _position.ValueChanged += OnPositionChanged;
            _rotationProperty.Updated += OnRotationUpdated;
        }

        // PORTED_RVA: 0x8b32f7c
        public void Translate(float x, float y)
        {
            Vector2D position = _position.Value;
            _position.SetValue(position.x + x, position.y + y);
        }

        // PORTED_RVA: 0x8b330ac
        public void Translate(Vector2D offset)
        {
            Translate(offset.x, offset.y);
        }

        // PORTED_RVA: 0x8b330b0
        public void SetDirection(Vector2D direction)
        {
            float oldRotation = _rotationProperty.Value;
            float newRotation = Vector2D.DirectionAngle(direction);
            _rotationProperty.Value = newRotation;
            CallRotationChanged(oldRotation, newRotation);
        }

        // PORTED_RVA: 0x8b331c0
        private void OnPositionChanged(float oldX, float oldY, float newX, float newY)
        {
            CallPositionChanged(oldX, oldY, newX, newY);
        }

        // PORTED_RVA: 0x8b33208
        private void OnRotationUpdated(float oldValue, float newValue)
        {
            CallRotationChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b331e4
        private void CallPositionChanged(float oldX, float oldY, float newX, float newY)
        {
            PositionChanged?.Invoke(this, oldX, oldY, newX, newY);
        }

        // PORTED_RVA: 0x8b3319c
        private void CallRotationChanged(float oldRotation, float newRotation)
        {
            RotationChanged?.Invoke(this, oldRotation, newRotation);
        }
    }
}
