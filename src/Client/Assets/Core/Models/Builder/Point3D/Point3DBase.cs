// PORTED_CLASS: Assets.Core.Models.Builder.Point3D.Point3DBase
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using UnityEngine;

namespace Assets.Core.Models.Builder.Point3D
{
    public abstract class Point3DBase : TypedDescription, IPoint3D, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5ed68fc
        protected Point3DBase(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        // PORTED_RVA: 0x5ed6a64
        public Vector3 Generate(IEntity entity, IArguments arguments = default)
        {
            return OnGenerate(entity, arguments);
        }

        protected abstract Vector3 OnGenerate(IEntity entity, IArguments arguments);
    }
}
