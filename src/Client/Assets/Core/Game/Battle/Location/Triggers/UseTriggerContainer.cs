// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.UseTriggerContainer
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class UseTriggerContainer : MonoBehaviour
    {
        public Transform Transform;
        public Collider Collider;
        public NavMeshObstacle Obstacle;
        public Collider AttackCollider;
        public List<RotateAnimation> RotateAnimations = new List<RotateAnimation>();
        public List<LineAnimation> LineAnimations = new List<LineAnimation>();
        public List<GameObject> OpenObject = new List<GameObject>();
        public List<GameObject> CloseObject = new List<GameObject>();
        public Animator Animator;
        public float Radius;
        public string Requirement;

        // PORTED_RVA: 0x4ac297c
        public UseTriggerContainer()
        {
        }
    }
}
