// PORTED_CLASS: Assets.Core.Game.Battle.Location.BunkerComputerContainer
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Game.Battle.Location
{
    public class BunkerComputerContainer : MonoBehaviour
    {
        public Transform Transform;
        public Collider Collider;
        public NavMeshObstacle Obstacle;
        public float Radius;
        public GameObject ScreenBlocker;
        public GameObject Lamp;
        public ParticleSystem TerminalSfx;

        // PORTED_RVA: 0x4ab737c
        public BunkerComputerContainer()
        {
        }
    }
}
