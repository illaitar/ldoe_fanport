// PORTED_CLASS: Assets.Core.Models.Builder.Point3D.ZeroPoint3D
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Builder.Point3D
{
    public class ZeroPoint3D : Point3DBase
    {
        // PORTED_RVA: 0x5ed6b10
        // PORTED_RVA: 0x5ed6c54
        public static ZeroPoint3D Instance { get; } = new ZeroPoint3D();

        // PORTED_RVA: 0x5ed6b68
        private ZeroPoint3D()
            : base(EmptyRaw.Default)
        {
        }

        // PORTED_RVA: 0x5ed6c10
        protected override Vector3 OnGenerate(IEntity entity, IArguments arguments)
        {
            return Vector3.zero;
        }
    }
}
