// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.FungusHands.FungusHandController
using System;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.FungusHands
{
    [Serializable]
    public class FungusHandController : MonoBehaviour
    {
        public Transform Target;
        public Transform DefaultTarget;
        public float ActiveTargetHeight = 1.25f;
        public float ShakeAmplitude = 0.5f;
        public float ShakeSpeed = 0.5f;
        [HideInInspector]
        public float ShakeDesync;

        // PORTED_RVA: 0x4b8b094
        public void Awake()
        {
            ShakeDesync = UnityEngine.Random.Range(0f, 100f);
        }

        // PORTED_RVA: 0x4b8b0bc
        public FungusHandController()
        {
        }
    }
}
