// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CanStopPushingChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CanStopPushingChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6054d1c
        public CanStopPushingChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6054d20
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            Quaternion rotation = character.Transport.Rotation;
            Vector3 source = character.Transport.PositionProperty.Value;
            Vector3 direction = rotation * (Vector3.left * 0.6f);
            return CheckPoint(source, direction, rotation);
        }

        // PORTED_RVA: 0x6054e88
        private bool CheckPoint(Vector3 source, Vector3 direction, Quaternion rotation)
        {
            int mask = LayerMask.GetMask("Obstacle") | LayerMask.GetMask("ObstacleRagdoll");
            return Physics.OverlapBox(source + direction, new Vector3(0.3f, 0.5f, 0.5f), rotation, mask).Length == 0;
        }
    }
}
