// PORTED_CLASS: RoadGenerator.Bumpers.BumperData
using System;
using UnityEngine;

namespace RoadGenerator.Bumpers
{
    [Serializable]
    public class BumperData
    {
        public RoadType RoadType;
        [Header("Bumpers Mesh")]
        public Mesh BeamMesh;
        public Mesh RackMesh;
        [Header("GameObject Bumpers (Beam is not used)")]
        public bool UseGameObjectBumpers;
        public GameObject RackPrefab;
        public float RackDistance;
        [Space]
        [Header("General Settings")]
        public Material BumperMaterial;
        public bool AddFromPivot;
        public bool isClipped;
        public float CenterRoadOffset;
        [Range(0f, 100f)]
        public int BumperSkipChance;
        [Header("Beam Settings")]
        public float BumperXOffset;
        public float BumperZOffset;
        public bool isBend;
        [Header("Rack Settings")]
        public float RackHorizontalOffset;
        public float RackVerticalOffset;
        public bool AddRackAtEnd;
        public Mesh CustomEndRackMesh;
        [Space]
        public Vector2 RandomXRotationRange;
        public Vector2 RandomYRotationRange;
        public Vector2 RandomZRotationRange;

        // PORTED_RVA: 0x544d404
        public BumperData()
        {
        }
    }
}
