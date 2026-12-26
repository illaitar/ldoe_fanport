// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationDecorContainer
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationDecorContainer : global::Client.Game.Battle.Location.Generation.HelperTools.LocationObjectBaseContainer
    {
        public global::UnityEngine.Transform Transform;
        public global::UnityEngine.GameObject GameObject;
        public global::UnityEngine.Collider Collider;
        public global::UnityEngine.AI.NavMeshObstacle Obstacle;
        public global::System.Collections.Generic.List<global::UnityEngine.BoxCollider> ResourceCheckers = new global::System.Collections.Generic.List<global::UnityEngine.BoxCollider>();
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject MiniMapIconLive;
        public global::UnityEngine.GameObject MiniMapIconLoot;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.PhysicalCollisionController> PhysicalCollisionControllers;

        // PORTED_RVA: 0x4ad0604
        private void Reset()
        {
            Transform = transform;
            GameObject = gameObject;
            BoxCollider[] componentsInChildren = GetComponentsInChildren<BoxCollider>();
            for (int i = 0; i < componentsInChildren.Length; i++)
            {
                BoxCollider boxCollider = componentsInChildren[i];
                if (boxCollider.gameObject.layer == LayerMask.NameToLayer("Ignore Raycast"))
                {
                    ResourceCheckers.Add(boxCollider);
                }
            }
            Obstacle = GetComponentInChildren<NavMeshObstacle>();
            Collider = Obstacle.GetComponent<Collider>();
            PhysicalCollisionControllers = new List<global::Assets.Core.Game.Battle.Location.PhysicalCollisionController>(GetComponentsInChildren<global::Assets.Core.Game.Battle.Location.PhysicalCollisionController>());
        }

        // PORTED_RVA: 0x4ac9bf0
        public LocationDecorContainer()
        {
        }
    }
}
