// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.FungusHands.FungusHandsContainer
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.FungusHands
{
    public class FungusHandsContainer : MonoBehaviour
    {
        public Collider Trigger;
        public List<FungusHandController> Hands = new List<FungusHandController>();
        public float HandsSpeed = 5f;
        public float HandsSpeedAcceleration = 5f;

        // PORTED_RVA: 0x4b8b0d8
        public FungusHandsContainer()
        {
        }
    }
}
