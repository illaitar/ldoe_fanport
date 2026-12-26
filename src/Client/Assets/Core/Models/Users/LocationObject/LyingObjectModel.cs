// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LyingObjectModel
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObject
{
    public class LyingObjectModel : LocationObjectModel
    {
        protected readonly BoundsProperty _bounds;
        private readonly Vector3Property _position;
        private readonly Vector3Property _rotation;

        // PORTED_RVA: 0x607cb88
        public Bounds Bounds => _bounds.Value;

        // PORTED_RVA: 0x607cbcc
        public override Vector3 Position => _position.Value;

        // PORTED_RVA: 0x607cbe8
        public new Vector3 Rotation => _rotation.Value;

        // PORTED_RVA: 0x607cc04
        public LyingObjectModel(
            string uId,
            EntityContext context,
            LocationObjectDescription description,
            IDictionary<string, object> initNode,
            Vector3? overridenPosition = null,
            Vector3? overridenRotation = null)
            : base(uId, context, description, initNode)
        {
            Vector3 position = overridenPosition ?? initNode.GetVector3("position", default);
            _position = new Vector3Property(position);
            AddProperty("position", _position);
            _position.Changed += PositionOnChanged;

            Vector3 rotation = overridenRotation ?? initNode.GetVector3("rotation", default);
            _rotation = new Vector3Property(rotation);
            AddProperty("rotation", _rotation);
            _rotation.Changed += RotationOnChanged;

            _bounds = new BoundsProperty(new Bounds(_position.Value, Vector3.zero), false);
            AddProperty("bounds", _bounds);
        }

        // PORTED_RVA: 0x607cfd4
        private void PositionOnChanged(IProperty property)
        {
            MarkChanged();
        }

        // PORTED_RVA: 0x607cfd8
        private void RotationOnChanged(IProperty property)
        {
            MarkChanged();
        }

        // PORTED_RVA: 0x607cfdc
        public override void Place(Vector3 position, Vector3 rotation)
        {
            _position.Value = position;
            _rotation.Value = rotation;
        }
    }
}
