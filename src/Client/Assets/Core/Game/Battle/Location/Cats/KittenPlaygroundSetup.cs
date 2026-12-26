// PORTED_CLASS: Assets.Core.Game.Battle.Location.Cats.KittenPlaygroundSetup
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Cats
{
    public class KittenPlaygroundSetup
    {
        public KittenPlaygroundViewContainer Container;
        public Transform FeedPoint;
        public KittenInventoryStack KittenStack;
        public List<Transform> MovePoints;
        public float MoveSpeed;
        public float RotationSpeed;
        public KittenMovementState SharedState;

        // PORTED_RVA: 0x4b7e978
        public KittenPlaygroundSetup()
        {
        }
    }
}
