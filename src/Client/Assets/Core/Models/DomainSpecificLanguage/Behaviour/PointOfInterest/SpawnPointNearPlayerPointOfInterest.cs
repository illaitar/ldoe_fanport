// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.SpawnPointNearPlayerPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.NPC.SupportModel;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class SpawnPointNearPlayerPointOfInterest : PointOfInterest
    {
        private readonly float _distance;

        // PORTED_RVA: 0x46b6fe0
        public SpawnPointNearPlayerPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _distance = descrNode.GetFloat("distance", 2.5f);
        }

        // PORTED_RVA: 0x46b7074
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            return SpawnNpcNearPlayerPoint.GetSpawnPoint(player.Character.Position, _distance);
        }
    }
}
