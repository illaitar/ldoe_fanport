// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CanGetOffBikeChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CanGetOffBikeChecker : LocationObjectCheckerBase
    {
        private readonly Vector3 _extends;
        private readonly float _distance;

        // PORTED_RVA: 0x6054654
        public CanGetOffBikeChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _extends = descrNode.GetVector3("extends", new Vector3(0.3f, 0.5f, 0.5f));
            _distance = descrNode.GetFloat("distance", 0.6f);
        }

        // PORTED_RVA: 0x6054714
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            Quaternion rotation = character.Transport.Rotation;
            PaintPatternView patternView = context.References.TransportViews[character.Transport.TransportDescription.Id].PaintPatternViews[character.Transport.PaintPattern];
            foreach (Vector3 dir in patternView.GetOnBikeDirections)
            {
                if (CheckPoint(character.Position, rotation * (dir * patternView.GetOnBikeDistance) * _distance, rotation))
                {
                    return CheckAngles(character.Transport.Rotation);
                }
            }
            return false;
        }

        // PORTED_RVA: 0x6054b94
        private bool CheckAngles(Quaternion angles)
        {
            return Vector3.Angle(Vector3.up, angles * Vector3.up) < 10f;
        }

        // PORTED_RVA: 0x60549e4
        private bool CheckPoint(Vector3 source, Vector3 direction, Quaternion rotation)
        {
            int mask = LayerMask.GetMask("Obstacle") | LayerMask.GetMask("ObstacleRagdoll");
            return Physics.OverlapBox(source + direction, _extends, rotation, mask).Length == 0;
        }
    }
}
