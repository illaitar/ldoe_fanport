// PORTED_CLASS: Assets.LocationGenerator.LocationGeneratorData
using System;
using UnityEngine;

namespace Assets.LocationGenerator
{
    [Serializable]
    public class LocationGeneratorData
    {
        [Header("Location Settings")]
        public int locationSize = 380;
        public int gap = 30;
        public int bigPointsNumberMin = 3;
        public int bigPointsNumberMax = 5;
        public int smallPointsNumberMin = 3;
        public int smallPointsNumberMax = 5;
        public float smallPointsChance = 0.5f;
        public float minDistanceBetweenBig = 100f;

        [Header("Gravity and magnetic")]
        public float gravityFactor = 20f;
        public float magneticPower = 70f;
        public float lineAttachmentTrashhold = 20f;

        [Header("Mutation Rate")]
        [Range(0f, 1f)]
        public float mutationRateBetweenBig = 0.425f;
        [Range(0f, 1f)]
        public float mutationRateBetweenSmall = 0.102f;
        [Range(0f, 1f)]
        public float mutationRateBetweenDifferent = 0.3f;
        [Range(0f, 1f)]
        public float mutationRateConnections = 0.236f;
        public bool connectionOnlyBetweenMicro;

        [Header("Roads")]
        public int strokeNearPoint = 10;
        public float minAngleDelta = 0.5f;
        public int roadsWalkersIterations = 12;
        public int crossroadsPadding = 10;
        public int roadSubdivideCount = 2;
        public float roadSubdivideTrashhold = 20f;
        public float roadVibrationFactor = 0.05f;
        public float crossroadsRotationStep = 1f;
        public float crossroadsMinDistance = 35f;

        [Header("Obstacles")]
        public float obstacleStep = 5f;
        public float obstacleMarginFromSectionStart = 5f;
        public float obstacleMarginFromSectionEnd = 5f;
        [Range(0f, 1f)]
        public float obstacleFillRatio = 0.8f;
        [Range(0f, 1f)]
        public float micropointsFillRatio = 0.1f;
        public float bigRoadHorizontalSize = 5f;
        public float smallRoadHorizontalSize = 2.5f;

        [Header("Advanced Options")]
        public float minDistanceFromBigInBigRoad = 100f;
        public float minDistanceFromAnyInBigRoad = 40f;
        public float minDistanceFromBigInSmallRoad = 100f;
        public float minDistanceFromAnyInSmallRoad = 70f;
        public float minDistanceFromCrossroadOnBigRoad = 50f;
        public float minDistanceFromCrossroadOnSmallRoad = 20f;

        [Space]
        public int bigPointsOnBigRoadMin = 3;
        public int bigPointsOnBigRoadMax = 3;
        public int bigPointsOnSmallRoadMin = 3;
        public int bigPointsOnSmallRoadMax = 3;

        [Space]
        public int smallPointsOnBigRoadMin = 3;
        public int smallPointsOnBigRoadMax = 3;
        public int smallPointsOnSmallRoadMin = 3;
        public int smallPointsOnSmallRoadMax = 3;

        [Space]
        public float roadGapInPoint = 5f;

        [Header("Decor")]
        public int decorIterationsNum = 1500;
        public int screeningMargin = 4;
        public int lowDecorMargin = 10;

        // PORTED_RVA: 0x8cb16a8
        public LocationGeneratorData()
        {
        }
    }
}
