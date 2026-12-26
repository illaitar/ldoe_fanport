// PORTED_CLASS: Assets.Core.Game.Battle.Location.BunkerLiftContainer
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Game.Battle.Location
{
    public class BunkerLiftContainer : MonoBehaviour
    {
        public Transform Transform;
        public Transform TargetTransform;
        public Collider Collider;
        public NavMeshObstacle Obstacle;
        public float Radius;
        public Animator Animator;
        public ParticleSystem OpenSfx;
        public ParticleSystem StuckSfx;
        public float StuckShakeDelay;
        [Space]
        public LiftRequirement Requirement;
        public List<int> LevelIndexes;
        public string EntrancePointId;
        public string CodeLocationId = "bunker";
        public string LocationObjectId = "bunker_lift";

        // PORTED_RVA: 0x4ab88b0
        public BunkerLiftContainer()
        {
        }
    }
}
