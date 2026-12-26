// PORTED_CLASS: Assets.Core.Game.Battle.Location.Campfires.CampfireContainer
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Game.Battle.Location.Campfires
{
    public class CampfireContainer : MonoBehaviour
    {
        [Space]
        public SphereCollider UseCollider;
        public Transform UseTransform;
        public NavMeshObstacle Obstacle;
        public BoxCollider ResourceChecker;
        [Space]
        public List<GameObject> EnableObjects;
        public List<ParticleSystem> EnableParticles;
        [Space]
        public CampfireArea CampfireArea;
        [Space]
        public Renderer LightRenderer;
        public Material LightRendererMaterial;

        // PORTED_RVA: 0x4b82898
        public CampfireContainer()
        {
        }
    }
}
