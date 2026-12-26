// PORTED_CLASS: Assets.Core.Game.Battle.Location.Cats.PlaygroundKittensContainer
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Cats
{
    public class PlaygroundKittensContainer : MonoBehaviour
    {
        public Transform KittensParent;
        public GameObject KittenPrefab;
        public List<Transform> MovePoints;
        public List<Transform> FeedPoints;
        public float MoveSpeed = 0.5f;
        public float RotationSpeed = 360f;

        // PORTED_RVA: 0x4b8125c
        public PlaygroundKittensContainer()
        {
        }
    }
}
