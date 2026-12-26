// PORTED_CLASS: Assets.Core.Models.Builder.Point3D.SimplePoint3D
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Builder.Point3D
{
    public class SimplePoint3D : Point3DBase
    {
        private readonly Vector3 _point;

        // PORTED_RVA: 0x5ed6a70
        public SimplePoint3D(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _point = descrNode.GetVector3("point");
        }

        // PORTED_RVA: 0x5ed6b04
        protected override Vector3 OnGenerate(IEntity entity, IArguments arguments)
        {
            return _point;
        }
    }
}
