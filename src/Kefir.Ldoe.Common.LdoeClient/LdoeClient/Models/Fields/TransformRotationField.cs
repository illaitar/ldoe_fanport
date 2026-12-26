// PORTED_CLASS: LdoeClient.Models.Fields.TransformRotationField
using System;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.Transform;

namespace LdoeClient.Models.Fields
{
    public class TransformRotationField : Field<float>, ITransformRotationField, IField<float>, IListener
    {
        private readonly ITransformModel _transform;

        // PORTED_RVA: 0x89b2150
        public override float Value => _transform.Rotation;

        // PORTED_RVA: 0x89b1e1c
        public TransformRotationField(IUpdater<IEntity> updater, ITransformModel field) : base(updater)
        {
            _transform = field;
        }

        // PORTED_RVA: 0x89b1e88
        public override void AddListener()
        {
            base.AddListener();
            _transform.RotationChanged += OnRotationChanged;
        }

        // PORTED_RVA: 0x89b1f9c
        public override void RemoveListener()
        {
            base.RemoveListener();
            _transform.RotationChanged -= OnRotationChanged;
        }

        // PORTED_RVA: 0x89b20b0
        private void OnRotationChanged(ITransformModel transform, float oldrotation, float newrotation)
        {
            if (Math.Abs(oldrotation - newrotation) > 0f)
            {
                MarkDirty(oldrotation);
            }
        }
    }
}
