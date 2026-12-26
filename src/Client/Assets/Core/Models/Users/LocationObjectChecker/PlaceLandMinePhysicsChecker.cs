// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.PlaceLandMinePhysicsChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class PlaceLandMinePhysicsChecker : PlacingObjectsPhysicsBaseChecker
    {
        private Vector3 _mineSize;

        // PORTED_RVA: 0x606336c
        public PlaceLandMinePhysicsChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _mineSize = descrNode.GetVector3("mine_size", default(Vector3));
        }

        // PORTED_RVA: 0x60633f0
        protected override Vector3 GetPlaceableObjectSize(BattleContext context, CharacterModel character)
        {
            return _mineSize;
        }
    }
}
