// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.PredictedTargetPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class PredictedTargetPointOfInterest : PointOfInterest
    {
        private readonly IAmount _time;
        private readonly float _maxNavMeshOffset;

        // PORTED_RVA: 0x46b1e38
        public PredictedTargetPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _time = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("time", 0f) });
            _maxNavMeshOffset = descrNode.GetFloat("max_navmesh_offset", 2f);
        }

        // PORTED_RVA: 0x46b1fb4
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            CharacterModel target = ResolveTarget(player, location, owner);
            if (target == null)
            {
                return owner.Position;
            }

            float time = (float)_time.Generate(player, arguments);
            Vector3 predicted = target.Position + ResolveVelocity(target) * time;
            var nearest = location.FindNearestPointOnNavMesh(predicted, _maxNavMeshOffset);
            return nearest.IsRight ? nearest.AsRight : target.Position;
        }

        // PORTED_RVA: 0x46b22ac
        private static Vector3 ResolveVelocity(CharacterModel target)
        {
            if (target.Transport != null)
            {
                return target.Transport.Velocity;
            }
            return Quaternion.Euler(target.Rotation) * Vector3.forward * target.GetSpeed();
        }

        // PORTED_RVA: 0x46b2200
        private static CharacterModel ResolveTarget(Player player, LocationModel location, CharacterModel owner)
        {
            if (owner.TargetPlayer)
            {
                return player.Character;
            }
            if (!string.IsNullOrEmpty(owner.TargetIndex))
            {
                return location.Characters.GetItem(owner.TargetIndex);
            }
            return null;
        }
    }
}
