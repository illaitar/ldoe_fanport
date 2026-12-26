// PORTED_CLASS: LdoeClient.Models.Battle.MoveModel
using System;
using LdoeClient.Models.Fields;
using Models.Maths;

namespace LdoeClient.Models.Battle
{
    public class MoveModel : FieldsModel, IMoveModel
    {
        private readonly ITransformPositionField _positionField;
        private readonly ITransformRotationField _rotationField;

        // PORTED_RVA: 0x8a1278c
        // PORTED_RVA: 0x8a1283c
        public event Action<Vector2D, Vector2D> PositionChanged;

        // PORTED_RVA: 0x8a128ec
        // PORTED_RVA: 0x8a1299c
        public event Action<float, float> RotationChanged;

        // PORTED_RVA: 0x8a12d40
        public Vector2D Position => _positionField.Value;

        // PORTED_RVA: 0x8a12de4
        public float Rotation => _rotationField.Value;

        // PORTED_RVA: 0x8a12a4c
        public MoveModel(ITransformPositionField positionField, ITransformRotationField rotationField)
        {
            _positionField = positionField;
            _rotationField = rotationField;
            _positionField.AddListener();
            _rotationField.AddListener();
            _positionField.ValueChanged += OnPositionChanged;
            _rotationField.ValueChanged += OnRotationChanged;
        }

        // PORTED_RVA: 0x8a12d08
        private void OnRotationChanged(string entityid, float oldvalue, float newvalue)
        {
            RotationChanged?.Invoke(oldvalue, newvalue);
        }

        // PORTED_RVA: 0x8a12d24
        private void OnPositionChanged(string entityid, Vector2D oldvalue, Vector2D newvalue)
        {
            PositionChanged?.Invoke(oldvalue, newvalue);
        }

        // PORTED_RVA: 0x8a12e88
        public void Dispose()
        {
            _positionField.RemoveListener();
            _rotationField.RemoveListener();
            _positionField.ValueChanged -= OnPositionChanged;
            _rotationField.ValueChanged -= OnRotationChanged;
        }
    }
}
