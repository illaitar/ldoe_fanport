// PORTED_CLASS: LdoeClient.Models.Fields.TransformPositionField
using System;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Maths;
using Models.Model.Transform;

namespace LdoeClient.Models.Fields
{
    public class TransformPositionField : Field<Vector2D>, ITransformPositionField, IField<Vector2D>, IListener
    {
        private readonly ITransformModel _transform;

        // PORTED_RVA: 0x89b1d78
        public override Vector2D Value => _transform.Position;

        // PORTED_RVA: 0x89b1a04
        public TransformPositionField(IUpdater<IEntity> updater, ITransformModel field) : base(updater)
        {
            _transform = field;
        }

        // PORTED_RVA: 0x89b1a70
        public override void AddListener()
        {
            base.AddListener();
            _transform.PositionChanged += OnPositionChanged;
        }

        // PORTED_RVA: 0x89b1b80
        public override void RemoveListener()
        {
            base.RemoveListener();
            _transform.PositionChanged -= OnPositionChanged;
        }

        // PORTED_RVA: 0x89b1c94
        private void OnPositionChanged(ITransformModel transform, float oldx, float oldy, float newx, float newy)
        {
            if (Math.Abs(oldx - newx) > 0f || Math.Abs(oldy - newy) > 0f)
            {
                MarkDirty(new Vector2D(oldx, oldy));
            }
        }
    }
}
