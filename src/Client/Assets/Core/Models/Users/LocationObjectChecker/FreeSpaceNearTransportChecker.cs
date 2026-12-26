// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.FreeSpaceNearTransportChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class FreeSpaceNearTransportChecker : LocationObjectCheckerBase
    {
        private readonly Vector3 _extends;
        private readonly float _distance;
        private readonly Vector3 _direction;

        // PORTED_RVA: 0x605a17c
        public FreeSpaceNearTransportChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _extends = descrNode.GetVector3("extends", new Vector3(0.6f, 1f, 1f));
            _distance = descrNode.GetFloat("distance", 1f);
            _direction = descrNode.GetVector3("direction", Vector3.left);
        }

        // PORTED_RVA: 0x605a29c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            Quaternion rotation = character.Transport.Rotation;
            if (!CheckPoint(character.Position, rotation * _direction * _distance, rotation))
            {
                return false;
            }
            return CheckAngles(character.Transport.Rotation);
        }

        // PORTED_RVA: 0x605a3ec
        private bool CheckPoint(Vector3 source, Vector3 direction, Quaternion rotation)
        {
            int mask = LayerMask.GetMask("Obstacle") | LayerMask.GetMask("ObstacleRagdoll");
            return Physics.OverlapBox(source + direction, _extends, rotation, mask).Length == 0;
        }

        // PORTED_RVA: 0x605a59c
        private bool CheckAngles(Quaternion angles)
        {
            return Vector3.Angle(Vector3.up, angles * Vector3.up) < 10f;
        }
    }
}
