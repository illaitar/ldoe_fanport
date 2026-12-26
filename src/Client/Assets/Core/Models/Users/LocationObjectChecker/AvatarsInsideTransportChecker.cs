// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.AvatarsInsideTransportChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class AvatarsInsideTransportChecker : LocationObjectCheckerBase
    {
        private readonly HashSet<string> _excludedAvatarIds;
        private readonly float _boundsPadding;

        // PORTED_RVA: 0x604f704
        public AvatarsInsideTransportChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _excludedAvatarIds = descrNode.GetHashSet<string>("excluded_avatar_ids");
            _boundsPadding = descrNode.GetFloat("bounds_padding", 0.35f);
        }

        // PORTED_RVA: 0x604f7d0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            TransportModel transport = GetTransport(target);
            Bounds bounds = new Bounds(transport.Bounds.center, transport.Bounds.extents + Vector3.one * _boundsPadding);
            foreach (CharacterModel character in context.LocationModel.Characters)
            {
                if (!character.IsDead &&
                    !_excludedAvatarIds.Contains(character.AvatarDescription.Id) &&
                    bounds.Contains(character.Position) &&
                    !context.LocationModel.CheckPointOnNavMesh(character.Position, -1, null, true))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x604fc04
        private TransportModel GetTransport(ILocationObject target)
        {
            if (target is TransportModel transport)
            {
                return transport;
            }
            if (target is TransportUsePointModel usePoint)
            {
                return usePoint.TransportModel;
            }
            return null;
        }
    }
}
