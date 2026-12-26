// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.DistanceCheckerBase
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public abstract class DistanceCheckerBase : LocationObjectCheckerBase
    {
        protected readonly float _sqrDistance;

        // PORTED_RVA: 0x6050564
        protected DistanceCheckerBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _sqrDistance = descrNode.GetFloat("sqr_distance", 0.1f);
        }

        // PORTED_RVA: 0x6050638
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return CheckDistance(context, owner, target);
        }

        // PORTED_RVA: 0x6057600
        protected bool CheckDistance(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            Vector3 ownerPos = owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 sourcePos = GetSourcePosition(context, new Vector3(ownerPos.x, 0f, ownerPos.z), target);
            float dx = ownerPos.x - sourcePos.x;
            float dz = ownerPos.z - sourcePos.z;
            return dx * dx + dz * dz <= _sqrDistance;
        }

        protected abstract Vector3 GetSourcePosition(BattleContext context, Vector3 ownerPosition, ILocationObject currentTarget);
    }
}
