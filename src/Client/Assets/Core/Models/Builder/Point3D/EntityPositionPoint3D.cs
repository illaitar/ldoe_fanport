// PORTED_CLASS: Assets.Core.Models.Builder.Point3D.EntityPositionPoint3D
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;
using UnityEngine;

namespace Assets.Core.Models.Builder.Point3D
{
    public class EntityPositionPoint3D : Point3DBase
    {
        // PORTED_RVA: 0x5ed68d8
        public EntityPositionPoint3D(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5ed6920
        protected override Vector3 OnGenerate(IEntity entity, IArguments arguments)
        {
            return entity.Get<IPrimitiveProperty<Vector3>>("position").Value;
        }
    }
}
