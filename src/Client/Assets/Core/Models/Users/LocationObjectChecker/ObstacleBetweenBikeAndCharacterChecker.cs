// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ObstacleBetweenBikeAndCharacterChecker
using System.Collections.Generic;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Models.Property;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ObstacleBetweenBikeAndCharacterChecker : LocationObjectCheckerBase
    {
        private readonly RaycastHit[] _cachedHits = new RaycastHit[10];

        // PORTED_RVA: 0x605f614
        public ObstacleBetweenBikeAndCharacterChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605f68c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            Vector3 ownerPos = owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 transportPos = GetTransportPosition(target);
            int hitCount = Physics.RaycastNonAlloc(ownerPos, transportPos - ownerPos, _cachedHits, Vector3.Distance(ownerPos, transportPos), LayerMask.GetMask("Obstacle"));
            for (int i = 0; i < hitCount; i++)
            {
                if (_cachedHits[i].collider.GetComponentInParent<StaticTransportController>() == null)
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x605fa48
        private static Vector3 GetTransportPosition(ILocationObject target)
        {
            if (target is TransportUsePointModel usePoint)
            {
                target = usePoint.TransportModel;
            }
            return target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
        }
    }
}
