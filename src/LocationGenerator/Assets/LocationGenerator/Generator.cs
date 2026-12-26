// PORTED_CLASS: Assets.LocationGenerator.Generator
using System;
using System.Buffers;
using System.Collections.Generic;
using LocationGenerator.Jobs;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

namespace Assets.LocationGenerator
{
    [Serializable]
    public class Generator
    {
        private class LineAttachData
        {
            public Point from;
            public int to;

            // PORTED_RVA: 0x8cabd18
            public LineAttachData(Point from, int to)
            {
                this.from = from;
                this.to = to;
            }
        }

        private class FusePair
        {
            public Road from;
            public Road to;
            public int mode;

            // PORTED_RVA: 0x8cabe70
            public FusePair(Road from, Road to)
            {
                this.from = from;
                this.to = to;
                mode = 0;
            }

            // PORTED_RVA: 0x8cabebc
            public FusePair(Road from, Road to, int mode)
            {
                this.from = from;
                this.to = to;
                this.mode = mode;
            }
        }

        private class PointPair
        {
            public Point from;
            public Point to;

            // PORTED_RVA: 0x8cabd5c
            public PointPair(Point from, Point to)
            {
                this.from = from;
                this.to = to;
            }

            // PORTED_RVA: 0x8caf8b0
            public override bool Equals(object obj)
            {
                if (obj is PointPair other)
                {
                    if (!from.Equals(other.from))
                    {
                        return false;
                    }
                    return to.Equals(other.to);
                }
                return false;
            }

            // PORTED_RVA: 0x8caf968
            public override int GetHashCode()
            {
                int hash = 17;
                hash = hash * 23 + (from != null ? from.GetHashCode() : 0);
                hash = hash * 23 + (to != null ? to.GetHashCode() : 0);
                return hash;
            }
        }

        [Serializable]
        public class Point
        {
            public bool isBig;
            public bool isSecondaryType;
            public Vector3 position;
            public float rotationY;
            [NonSerialized]
            public List<Point> connections = new List<Point>();
            public Point parent;
            public Color color;
            public int distanceFromEnd;
            public int innerConnectionCount;
            public bool inBigRoad;
            public bool inRoad;
            public int subSeed;
            public int[] splitRoadIds;
            public int[] splitPointsIds;
            public bool isDeadEnd;

            // PORTED_RVA: 0x8cacd30
            public Point(bool isBig, Vector3 position)
            {
                this.isBig = isBig;
                this.position = position;
            }

            // PORTED_RVA: 0x8cacdec
            public Point(bool isBig, Vector3 position, bool isSmall)
            {
                this.isBig = isBig;
                this.position = position;
                isSecondaryType = isSmall;
            }
        }

        [Serializable]
        public class Road
        {
            public Vector3[] points;
            public bool isBig;

            // PORTED_RVA: 0x8cabd54
            public Road()
            {
            }
        }

        [Serializable]
        public class CrossRoad
        {
            public Vector3 position;
            public int connectionsCount;
            public float rotation;
            public int[] roadIds;
            public int[] roadSubids;
            public int[] crossConnections;

            // PORTED_RVA: 0x8cabda0
            public CrossRoad(Vector3 position, int connectionsCount)
            {
                this.position = position;
                this.connectionsCount = connectionsCount;
                roadIds = new int[connectionsCount];
                roadSubids = new int[connectionsCount];
                crossConnections = new int[connectionsCount];
            }
        }

        [Serializable]
        public class RoadObstaclePoint
        {
            public Vector3 position;
            public float rotation;
            public int subSeed;
            public bool onBigRoad;

            // PORTED_RVA: 0x8cac8fc
            public RoadObstaclePoint(Vector3 position, float rotation, int subSeed, bool onBigRoad)
            {
                this.position = position;
                this.rotation = rotation;
                this.subSeed = subSeed;
                this.onBigRoad = onBigRoad;
            }
        }

        public struct ZoneSpawnData
        {
            public string name;
            public string behaviour;
            public int weight;

            // PORTED_RVA: 0x8caf9b8
            public ZoneSpawnData(string name, string behaviour, int weight)
            {
                this.name = name;
                this.behaviour = behaviour;
                this.weight = weight;
            }

            // PORTED_RVA: 0x8caf9f4
            public static int GetIndex(List<ZoneSpawnData> data, int seed, int zoneSubSeed)
            {
                int totalWeight = 0;
                for (int i = 0; i < data.Count; i++)
                {
                    totalWeight += data[i].weight;
                }
                if (data.Count <= 0)
                {
                    return 0;
                }
                int target = (int)(((ulong)Hash(seed, zoneSubSeed) * (ulong)totalWeight) >> 32);
                int cumulative = 0;
                for (int i = 0; i < data.Count; i++)
                {
                    cumulative += data[i].weight;
                    if (cumulative > target)
                    {
                        return i;
                    }
                }
                return 0;
            }

            // PORTED_RVA: 0x8cafb68
            private static uint Hash(int seed, int zoneSubSeed)
            {
                ulong z = ((ulong)(uint)zoneSubSeed | ((ulong)(uint)seed << 32)) + 0x9e3779b97f4a7c15UL;
                z = (z ^ (z >> 30)) * 0xbf58476d1ce4e5b9UL;
                z = (z ^ (z >> 27)) * 0x94d049bb133111ebUL;
                return (uint)((z ^ (z >> 31)) >> 32);
            }
        }

        public LocationGeneratorData data;
        public List<Road> roads = new List<Road>();
        public List<Point> points = new List<Point>();
        public List<CrossRoad> crossRoads = new List<CrossRoad>();
        public List<RoadObstaclePoint> roadObstaclePoints = new List<RoadObstaclePoint>();
        public List<RoadObstaclePoint> microPoints = new List<RoadObstaclePoint>();
        public List<Vector3> decorPoints = new List<Vector3>();
        public int pointsNumber = 3;
        public Point start;
        public Point finish;
        [Header("Gizmos")]
        public float gizmoSize = 1f;
        public bool showOnly;
        public int showIndex;
        public bool showOnlyRoads;
        public int roadIndex;
        private int seed;

        // PORTED_RVA: 0x8caf6ac
        public Generator()
        {
        }

        // PORTED_RVA: 0x8ca0ea4
        public void Generate()
        {
            seed = Random.seed;
            GenerateChaotic();
            MutateConnections();
            DoLineAttachment();
            for (int i = 0; i < 5; i++)
            {
                DoMagneticPower();
            }
            DoLineAttachment();
            KillIntersections();
            DoLineAttachment();
            AttachStart();
            GetEndSmell();
            CleanUp();
            ExtraRestore();
            GetEndSmell();
            GenerateRoadsModified();
            CalculateRealConnections();
            PlacePoints();
            PointShift();
            AttachInOut();
            RoadShatter();
            RoadSubdivide();
            SetCrossroads();
            FuseRoads();
            SetCrossroads();
            FuseRoads();
            SetCrossroads();
            FuseRoads();
            SetCrossroads();
            ClearCrossroads();
            ReconnectRoads();
            PlacePointsUltraV2();
            PrepareRoadsToConnect();
            RoadSubdivide();
            SetCrossroads();
            ClearCrossroads();
            RefillRoads();
            PrepareCrossroadsPoints();
            RotateCrossroadsNeural();
            ClearPoints();
            AttachPointsToRoads();
            FixRoads();
            SetSubSeeds();
            MoveBySeed();
        }

        // PORTED_RVA: 0x8ca1018
        public void GenerateChaotic()
        {
            points = new List<Point>();
            for (int i = 0; i < 150; i++)
            {
                int x = Random.Range(data.gap, data.locationSize - data.gap);
                int z = Random.Range(data.gap, data.locationSize - data.gap);
                points.Add(new Point(false, new Vector3(x, 0f, z), true));
            }
            start = new Point(true, new Vector3(data.gap, 0f, data.gap));
            finish = new Point(true, new Vector3(data.locationSize - data.gap, 0f, data.locationSize - data.gap));
            Point current = start;
            for (int step = 0; step < points.Count + 2; step++)
            {
                float bestDist = data.locationSize;
                int bestIndex = -1;
                for (int j = 0; j < points.Count; j++)
                {
                    if (current != points[j] && points[j].connections.Count == 0)
                    {
                        float dist = Vector3.Distance(current.position, points[j].position);
                        if (dist < bestDist)
                        {
                            bestDist = dist;
                            bestIndex = j;
                        }
                    }
                }
                if (bestIndex == -1)
                {
                    break;
                }
                current.connections.Add(points[bestIndex]);
                points[bestIndex].connections.Add(current);
                current = points[bestIndex];
            }
            current.connections.Add(finish);
            finish.parent = current;
            points.Add(start);
            points.Add(finish);
        }

        // PORTED_RVA: 0x8ca161c
        public void MutateConnections()
        {
            for (int i = 0; i < points.Count; i++)
            {
                if (Random.value < data.mutationRateConnections)
                {
                    int attempts = 0;
                    bool invalid;
                    bool alreadyConnected;
                    do
                    {
                        int target = Random.Range(0, points.Count);
                        int retry = 0;
                        while (i == target && retry < 15)
                        {
                            retry++;
                            target = Random.Range(0, points.Count);
                        }
                        invalid = retry == 15;
                        for (int a = 0; a < points.Count; a++)
                        {
                            bool intersected = false;
                            for (int b = 0; b < points[a].connections.Count; b++)
                            {
                                if (GeneratorUtils.DoSegmentsIntersect(points[i].position, points[target].position, points[a].position, points[a].connections[b].position))
                                {
                                    invalid = true;
                                    intersected = true;
                                    break;
                                }
                            }
                            if (intersected)
                            {
                                break;
                            }
                        }
                        if (data.connectionOnlyBetweenMicro)
                        {
                            if (!points[i].isSecondaryType || !points[target].isSecondaryType)
                            {
                                invalid = true;
                            }
                        }
                        alreadyConnected = points[i].connections.Contains(points[target]);
                        if (!alreadyConnected && !invalid)
                        {
                            points[i].connections.Add(points[target]);
                            break;
                        }
                        attempts++;
                    }
                    while ((alreadyConnected || invalid) && attempts < 5);
                }
            }
        }

        // PORTED_RVA: 0x8ca1a1c
        public void DoLineAttachment()
        {
            Dictionary<Point, LineAttachData> attachMap = new Dictionary<Point, LineAttachData>();
            for (int i = 0; i < points.Count; i++)
            {
                float bestDist = data.lineAttachmentTrashhold;
                int bestPoint = -1;
                int bestConn = -1;
                for (int j = 0; j < points.Count; j++)
                {
                    if (j != i)
                    {
                        for (int k = 0; k < points[j].connections.Count; k++)
                        {
                            if (points[j].connections[k] != points[i])
                            {
                                float dist = GeneratorUtils.DistancePointToLine(points[j].position, points[j].connections[k].position, points[i].position);
                                if (dist < bestDist)
                                {
                                    bestDist = dist;
                                    bestPoint = j;
                                    bestConn = k;
                                }
                            }
                        }
                    }
                }
                if (bestConn != -1)
                {
                    attachMap.Add(points[i], new LineAttachData(points[bestPoint], bestConn));
                }
            }
            foreach (KeyValuePair<Point, LineAttachData> pair in attachMap)
            {
                pair.Key.connections.Add(pair.Value.from.connections[pair.Value.to]);
                pair.Value.from.connections[pair.Value.to] = pair.Key;
            }
        }

        // PORTED_RVA: 0x8ca1f54
        public void DoMagneticPower()
        {
            Dictionary<Point, Point> mergeMap = new Dictionary<Point, Point>();
            HashSet<Point> locked = new HashSet<Point>();
            locked.Add(start);
            for (int i = 0; i < points.Count; i++)
            {
                if (!locked.Contains(points[i]))
                {
                    for (int j = 0; j < points.Count; j++)
                    {
                        if (i != j && !locked.Contains(points[j]) && Vector3.Distance(points[i].position, points[j].position) < data.magneticPower)
                        {
                            mergeMap.Add(points[i], points[j]);
                            locked.Add(points[i]);
                            locked.Add(points[j]);
                            break;
                        }
                    }
                }
            }
            for (int i = 0; i < points.Count; i++)
            {
                for (int j = points[i].connections.Count - 1; j >= 0; j--)
                {
                    if (mergeMap.ContainsKey(points[i].connections[j]))
                    {
                        points[i].connections[j] = mergeMap[points[i].connections[j]];
                    }
                }
                if (points[i].parent != null && mergeMap.ContainsKey(points[i].parent))
                {
                    points[i].parent = mergeMap[points[i].parent];
                }
            }
            foreach (KeyValuePair<Point, Point> pair in mergeMap)
            {
                pair.Value.position = Vector3.Lerp(pair.Key.position, pair.Value.position, 0.5f);
                for (int i = 0; i < pair.Key.connections.Count; i++)
                {
                    if (mergeMap.ContainsKey(pair.Key.connections[i]))
                    {
                        pair.Value.connections.Add(mergeMap[pair.Key.connections[i]]);
                    }
                    else
                    {
                        pair.Value.connections.Add(pair.Key.connections[i]);
                    }
                }
                if (pair.Key.parent != null)
                {
                    pair.Key.parent.connections.Remove(pair.Key);
                    pair.Key.parent.connections.Add(pair.Value);
                }
                if (!pair.Key.isSecondaryType && pair.Value.isSecondaryType)
                {
                    pair.Value.isSecondaryType = false;
                }
                if (pair.Key.isBig && !pair.Value.isBig)
                {
                    pair.Value.isSecondaryType = false;
                }
                points.Remove(pair.Key);
            }
        }

        // PORTED_RVA: 0x8ca2874
        public void KillIntersections()
        {
            List<Vector2Int> toRemove = new List<Vector2Int>();
            for (int i = 0; i < points.Count; i++)
            {
                for (int j = 0; j < points[i].connections.Count; j++)
                {
                    bool found = false;
                    for (int a = 0; a < points.Count; a++)
                    {
                        if (i != a)
                        {
                            for (int b = 0; b < points[a].connections.Count; b++)
                            {
                                if (GeneratorUtils.DoSegmentsIntersect(points[i].position, points[i].connections[j].position, points[a].position, points[a].connections[b].position))
                                {
                                    toRemove.Add(new Vector2Int(i, j));
                                    found = true;
                                    break;
                                }
                            }
                            if (found)
                            {
                                break;
                            }
                        }
                    }
                }
            }
            for (int k = toRemove.Count - 1; k >= 0; k--)
            {
                if (points[toRemove[k].x].connections[toRemove[k].y].parent == points[toRemove[k].x])
                {
                    points[toRemove[k].x].connections[toRemove[k].y].parent = null;
                }
                points[toRemove[k].x].connections.RemoveAt(toRemove[k].y);
            }
        }

        // PORTED_RVA: 0x8ca2cf0
        public void AttachStart()
        {
            points.Add(start);
        }

        // PORTED_RVA: 0x8ca2d94
        public void GetEndSmell()
        {
            List<Point> frontier = new List<Point>();
            frontier.Add(finish);
            List<Point> nextFrontier = new List<Point>();
            for (int step = 0; step < points.Count * 2; step++)
            {
                nextFrontier.Clear();
                for (int i = 0; i < points.Count; i++)
                {
                    if (points[i].distanceFromEnd == 0)
                    {
                        for (int j = 0; j < points[i].connections.Count; j++)
                        {
                            if (step == 0)
                            {
                                if (points[i].connections[j] == finish)
                                {
                                    points[i].distanceFromEnd = points[i].connections[j].distanceFromEnd + 1;
                                    nextFrontier.Add(points[i]);
                                }
                            }
                            else if (points[i].connections[j].distanceFromEnd == step)
                            {
                                points[i].distanceFromEnd = points[i].connections[j].distanceFromEnd + 1;
                                nextFrontier.Add(points[i]);
                            }
                        }
                        if (points[i].distanceFromEnd == 0 && points[i].parent != null && points[i].parent.distanceFromEnd != 0 && points[i].parent.distanceFromEnd == step)
                        {
                            points[i].distanceFromEnd = points[i].parent.distanceFromEnd + 1;
                            nextFrontier.Add(points[i]);
                        }
                        if (points[i].distanceFromEnd == 0)
                        {
                            for (int j = 0; j < frontier.Count; j++)
                            {
                                if (frontier[j].connections.Contains(points[i]))
                                {
                                    points[i].distanceFromEnd = frontier[j].distanceFromEnd + 1;
                                    nextFrontier.Add(points[i]);
                                }
                            }
                        }
                    }
                }
                frontier = new List<Point>(nextFrontier);
            }
            finish.distanceFromEnd = 0;
        }

        // PORTED_RVA: 0x8ca33b8
        public void CleanUp()
        {
            for (int i = 0; i < points.Count; i++)
            {
                HashSet<Point> unique = new HashSet<Point>(points[i].connections);
                points[i].connections = new List<Point>(unique);
                for (int j = points[i].connections.Count - 1; j >= 0; j--)
                {
                    if (points[i].connections[j] == points[i].parent || points[i].connections[j] == points[i])
                    {
                        points[i].connections.RemoveAt(j);
                    }
                }
            }
        }

        // PORTED_RVA: 0x8ca3660
        public void ExtraRestore()
        {
            if (finish.connections.Count != 0)
            {
                return;
            }
            float bestDist = data.locationSize;
            int bestIndex = 0;
            for (int i = 0; i < points.Count; i++)
            {
                if (points[i] != finish)
                {
                    float dist = Vector3.Distance(points[i].position, finish.position);
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        bestIndex = i;
                    }
                }
            }
            points[bestIndex].connections.Add(finish);
            finish.connections.Add(points[bestIndex]);
        }

        // PORTED_RVA: 0x8ca3900
        public void GenerateRoadsModified()
        {
            roads = new List<Road>();
            Road mainRoad = new Road();
            List<Vector3> mainRoadPoints = new List<Vector3>();
            Point current = start;
            List<PointPair> usedPairs = new List<PointPair>();
            List<Point> visitedPoints = new List<Point>();
            for (int step = 0; step < 150; step++)
            {
                mainRoadPoints.Add(current.position);
                visitedPoints.Add(current);
                if (current.connections.Count == 0)
                {
                    break;
                }
                List<Point> candidates = new List<Point>();
                for (int i = 0; i < points.Count; i++)
                {
                    if (points[i].connections.Contains(current) && points[i].distanceFromEnd <= current.distanceFromEnd && !mainRoadPoints.Contains(points[i].position))
                    {
                        candidates.Add(points[i]);
                    }
                }
                if (candidates.Count == 0)
                {
                    Point next = null;
                    int retry = 0;
                    do
                    {
                        int idx = Random.Range(0, current.connections.Count);
                        next = current.connections[idx];
                        if (!mainRoadPoints.Contains(next.position) && next.distanceFromEnd <= current.distanceFromEnd)
                        {
                            break;
                        }
                        retry++;
                    }
                    while (retry < 25);
                    if (retry == 25)
                    {
                        break;
                    }
                    usedPairs.Add(new PointPair(current, next));
                    usedPairs.Add(new PointPair(next, current));
                    current.inBigRoad = true;
                    current.inRoad = true;
                    current = next;
                }
                else
                {
                    Point chosen = candidates[Random.Range(0, candidates.Count)];
                    usedPairs.Add(new PointPair(chosen, current));
                    usedPairs.Add(new PointPair(current, chosen));
                    chosen.inBigRoad = true;
                    chosen.inRoad = true;
                    current = chosen;
                }
            }
            mainRoad.points = mainRoadPoints.ToArray();
            roads.Add(mainRoad);
            List<Point> branchStarts = new List<Point>();
            for (int i = 0; i < points.Count; i++)
            {
                if (mainRoadPoints.Contains(points[i].position))
                {
                    branchStarts.Add(points[i]);
                }
            }
            for (int iter = 0; iter < data.roadsWalkersIterations; iter++)
            {
                if (branchStarts.Count == 0)
                {
                    return;
                }
                Point walker = branchStarts[Random.Range(0, branchStarts.Count)];
                int usedCount = 0;
                for (int i = 0; i < usedPairs.Count; i++)
                {
                    if (usedPairs[i].from == walker)
                    {
                        usedCount++;
                    }
                }
                if (usedCount >= walker.connections.Count)
                {
                    branchStarts.Remove(walker);
                    continue;
                }
                List<Vector3> roadPoints = new List<Vector3>();
                roadPoints.Add(walker.position);
                for (int step = 0; step < 150; step++)
                {
                    if (walker.connections.Count == 0)
                    {
                        break;
                    }
                    int nextIdx = Random.Range(0, walker.connections.Count);
                    if (usedPairs.Contains(new PointPair(walker, walker.connections[nextIdx])))
                    {
                        continue;
                    }
                    if (roadPoints.Contains(walker.connections[nextIdx].position))
                    {
                        continue;
                    }
                    usedPairs.Add(new PointPair(walker, walker.connections[nextIdx]));
                    usedPairs.Add(new PointPair(walker.connections[nextIdx], walker));
                    roadPoints.Add(walker.connections[nextIdx].position);
                    walker = walker.connections[nextIdx];
                    walker.inRoad = true;
                    branchStarts.Add(walker);
                    if (visitedPoints.Contains(walker))
                    {
                        break;
                    }
                    visitedPoints.Add(walker);
                }
                if (roadPoints.Count > 1)
                {
                    Road sideRoad = new Road();
                    sideRoad.points = roadPoints.ToArray();
                    roads.Add(sideRoad);
                }
            }
        }

        // PORTED_RVA: 0x8ca4828
        public void CalculateRealConnections()
        {
            for (int i = 0; i < points.Count; i++)
            {
                if (points[i].parent != null)
                {
                    points[i].parent.innerConnectionCount++;
                }
                for (int j = 0; j < points[i].connections.Count; j++)
                {
                    points[i].connections[j].innerConnectionCount++;
                }
            }
        }

        // PORTED_RVA: 0x8ca4968
        public void PlacePoints()
        {
            List<Point> selected = new List<Point>();
            int attempts = 0;
            bool tooClose;
            do
            {
                int targetCount = Random.Range(data.bigPointsNumberMin, data.bigPointsNumberMax + 1);
                selected = new List<Point>();
                for (int i = 0; i < targetCount; i++)
                {
                    int idx = Random.Range(0, points.Count);
                    int retry = 0;
                    while ((selected.Contains(points[idx]) || !points[idx].inBigRoad || points[idx] == start || points[idx] == finish) && retry < 20)
                    {
                        retry++;
                        idx = Random.Range(0, points.Count);
                    }
                    points[idx].isBig = true;
                    selected.Add(points[idx]);
                }
                tooClose = false;
                for (int i = 0; i < selected.Count; i++)
                {
                    for (int j = 0; j < selected.Count; j++)
                    {
                        if (i != j && Vector3.Distance(selected[i].position, selected[j].position) < data.minDistanceBetweenBig)
                        {
                            tooClose = true;
                            break;
                        }
                    }
                    if (tooClose)
                    {
                        break;
                    }
                }
                attempts++;
            }
            while ((selected.Count < data.bigPointsNumberMin || tooClose) && selected.Count <= data.bigPointsNumberMax && attempts < 100);
            for (int i = 0; i < selected.Count; i++)
            {
                selected[i].isBig = true;
            }
            if (attempts < 50)
            {
                bool secondaryTooClose;
                do
                {
                    int targetCount = Random.Range(data.smallPointsNumberMin, data.smallPointsNumberMax + 1);
                    selected = new List<Point>();
                    for (int i = 0; i < targetCount; i++)
                    {
                        int idx = Random.Range(0, points.Count);
                        int retry = 0;
                        while ((selected.Contains(points[idx]) || !points[idx].inRoad || points[idx] == start || points[idx] == finish) && retry < 20)
                        {
                            retry++;
                            idx = Random.Range(0, points.Count);
                        }
                        selected.Add(points[idx]);
                    }
                    secondaryTooClose = false;
                    for (int i = 0; i < selected.Count; i++)
                    {
                        for (int j = 0; j < selected.Count; j++)
                        {
                            if (i != j && Vector3.Distance(selected[i].position, selected[j].position) < data.minDistanceBetweenBig)
                            {
                                secondaryTooClose = true;
                                break;
                            }
                        }
                        if (secondaryTooClose)
                        {
                            break;
                        }
                    }
                    attempts++;
                }
                while (secondaryTooClose && attempts < 50);
            }
            for (int i = 0; i < selected.Count; i++)
            {
                selected[i].isSecondaryType = false;
            }
        }

        // PORTED_RVA: 0x8ca509c
        public void PointShift()
        {
            List<Vector3> newPositions = new List<Vector3>(points.Count);
            for (int i = 0; i < points.Count; i++)
            {
                Vector3 pos = points[i].position;
                if (points[i].connections.Count > 0 && points[i] != finish && points[i] != start)
                {
                    int idx = Random.Range(0, points[i].connections.Count);
                    pos = Vector3.Lerp(points[i].position, points[i].connections[idx].position, 0.5f);
                }
                newPositions.Add(pos);
            }
            for (int i = 0; i < points.Count; i++)
            {
                points[i].position = newPositions[i];
            }
        }

        // PORTED_RVA: 0x8ca53b4
        public void AttachInOut()
        {
            Road startRoad = new Road();
            startRoad.isBig = true;
            startRoad.points = new Vector3[]
            {
                new Vector3(-20f, 0f, -20f),
                start.position
            };
            roads.Add(startRoad);
            Road finishRoad = new Road();
            finishRoad.isBig = true;
            finishRoad.points = new Vector3[]
            {
                new Vector3(data.locationSize + 20, 0f, data.locationSize + 20),
                finish.position
            };
            roads.Add(finishRoad);
        }

        // PORTED_RVA: 0x8ca5608
        public void RoadShatter()
        {
            List<Road> shattered = new List<Road>();
            for (int i = 0; i < roads.Count; i++)
            {
                for (int j = 0; j < roads[i].points.Length - 1; j++)
                {
                    Road segment = new Road();
                    segment.points = new Vector3[]
                    {
                        roads[i].points[j],
                        roads[i].points[j + 1]
                    };
                    segment.isBig = roads[i].isBig || i == 0;
                    shattered.Add(segment);
                }
            }
            roads = shattered;
        }

        // PORTED_RVA: 0x8ca58c8
        public void RoadSubdivide()
        {
            for (int i = 0; i < roads.Count; i++)
            {
                for (int iter = 0; iter < data.roadSubdivideCount; iter++)
                {
                    List<Vector3> newPoints = new List<Vector3>();
                    for (int j = 0; j < roads[i].points.Length - 1; j++)
                    {
                        newPoints.Add(roads[i].points[j]);
                        float dist = Vector3.Distance(roads[i].points[j], roads[i].points[j + 1]);
                        if (dist > data.roadSubdivideTrashhold)
                        {
                            Vector3 mid = Vector3.Lerp(roads[i].points[j], roads[i].points[j + 1], 0.5f);
                            Vector3 cross = GeneratorUtils.GetCross(roads[i].points[j], roads[i].points[j + 1]);
                            float vib = data.roadVibrationFactor;
                            float rand = Random.value;
                            int sign = Random.Range(0, 2) * 2 - 1;
                            newPoints.Add(mid + cross * vib * rand * dist * sign);
                        }
                    }
                    newPoints.Add(roads[i].points[roads[i].points.Length - 1]);
                    roads[i].points = newPoints.ToArray();
                }
            }
        }

        // PORTED_RVA: 0x8ca5ed0
        public void SetCrossroads()
        {
            crossRoads = new List<CrossRoad>();
            for (int i = 0; i < roads.Count; i++)
            {
                for (int j = 0; j < roads[i].points.Length; j++)
                {
                    bool exists = false;
                    for (int c = 0; c < crossRoads.Count; c++)
                    {
                        if (crossRoads[c].position == roads[i].points[j])
                        {
                            exists = true;
                            break;
                        }
                    }
                    if (exists)
                    {
                        continue;
                    }
                    int count = 1;
                    for (int a = 0; a < roads.Count; a++)
                    {
                        if (a != i)
                        {
                            for (int b = 0; b < roads[a].points.Length; b++)
                            {
                                if (roads[i].points[j] == roads[a].points[b])
                                {
                                    count++;
                                }
                            }
                        }
                    }
                    if (count > 1)
                    {
                        crossRoads.Add(new CrossRoad(roads[i].points[j], count));
                    }
                }
            }
        }

        // PORTED_RVA: 0x8ca62ac
        public void FuseRoads()
        {
            List<Road> usedRoads = new List<Road>();
            List<FusePair> fusePairs = new List<FusePair>();
            List<Vector3> crossroadPositions = new List<Vector3>();
            for (int i = 0; i < crossRoads.Count; i++)
            {
                if (crossRoads[i].connectionsCount > 2)
                {
                    crossroadPositions.Add(crossRoads[i].position);
                }
            }
            for (int i = 0; i < roads.Count; i++)
            {
                if (!usedRoads.Contains(roads[i]))
                {
                    for (int j = 0; j < roads.Count; j++)
                    {
                        if (i != j && roads[i].isBig == roads[j].isBig && !usedRoads.Contains(roads[j]))
                        {
                            if (roads[i].points[0] == roads[j].points[roads[j].points.Length - 1] && !crossroadPositions.Contains(roads[i].points[0]))
                            {
                                usedRoads.Add(roads[i]);
                                usedRoads.Add(roads[j]);
                                fusePairs.Add(new FusePair(roads[i], roads[j]));
                                break;
                            }
                            if (roads[i].points[0] == roads[j].points[0] && !crossroadPositions.Contains(roads[i].points[0]))
                            {
                                usedRoads.Add(roads[i]);
                                usedRoads.Add(roads[j]);
                                fusePairs.Add(new FusePair(roads[i], roads[j], 1));
                            }
                            if (roads[i].points[roads[i].points.Length - 1] == roads[j].points[roads[j].points.Length - 1] && !crossroadPositions.Contains(roads[i].points[roads[i].points.Length - 1]))
                            {
                                usedRoads.Add(roads[i]);
                                usedRoads.Add(roads[j]);
                                fusePairs.Add(new FusePair(roads[i], roads[j], 2));
                            }
                        }
                    }
                }
            }
            for (int i = 0; i < fusePairs.Count; i++)
            {
                if (fusePairs[i].mode == 0)
                {
                    List<Vector3> combined = new List<Vector3>(fusePairs[i].to.points);
                    combined.AddRange(fusePairs[i].from.points);
                    combined.RemoveAt(fusePairs[i].to.points.Length);
                    fusePairs[i].to.points = combined.ToArray();
                    roads.Remove(fusePairs[i].from);
                }
                else if (fusePairs[i].mode == 1)
                {
                    List<Vector3> combined = new List<Vector3>(fusePairs[i].to.points);
                    combined.AddRange(fusePairs[i].from.points);
                    combined.RemoveAt(fusePairs[i].to.points.Length);
                    combined.Reverse();
                    fusePairs[i].to.points = combined.ToArray();
                    roads.Remove(fusePairs[i].from);
                }
                else if (fusePairs[i].mode == 2)
                {
                    List<Vector3> combined = new List<Vector3>(fusePairs[i].to.points);
                    List<Vector3> reversedFrom = new List<Vector3>(fusePairs[i].from.points);
                    reversedFrom.Reverse();
                    combined.AddRange(reversedFrom);
                    combined.RemoveAt(fusePairs[i].to.points.Length);
                    combined.Reverse();
                    fusePairs[i].to.points = combined.ToArray();
                    roads.Remove(fusePairs[i].from);
                }
            }
        }

        // PORTED_RVA: 0x8ca7184
        public void ClearCrossroads()
        {
            for (int i = 0; i < roads.Count; i++)
            {
                if (roads[i].isBig)
                {
                    continue;
                }
                bool startAtCross = false;
                bool endAtCross = false;
                int startCrossIdx = -1;
                int endCrossIdx = -1;
                for (int c = 0; c < crossRoads.Count; c++)
                {
                    if (crossRoads[c].connectionsCount > 3)
                    {
                        if (!startAtCross && roads[i].points[0] == crossRoads[c].position)
                        {
                            startAtCross = true;
                            startCrossIdx = c;
                        }
                        if (!endAtCross && roads[i].points[roads[i].points.Length - 1] == crossRoads[c].position)
                        {
                            endAtCross = true;
                            endCrossIdx = c;
                        }
                    }
                }
                if (!startAtCross && !endAtCross)
                {
                    continue;
                }
                float bestStartDistSq = data.locationSize * data.locationSize;
                float bestEndDistSq = data.locationSize * data.locationSize;
                Vector3 bestStartPos = Vector3.zero;
                Vector3 bestEndPos = Vector3.zero;
                for (int j = 0; j < roads.Count; j++)
                {
                    if (j == i)
                    {
                        continue;
                    }
                    if (startAtCross && GeneratorUtils.ArrayContainsVector3(roads[j].points, crossRoads[startCrossIdx].position))
                    {
                        for (int k = 0; k < roads[j].points.Length; k++)
                        {
                            if (roads[j].points[k] != roads[i].points[0])
                            {
                                float sqrDist = (roads[j].points[k] - roads[i].points[1]).sqrMagnitude;
                                if (sqrDist < bestStartDistSq && sqrDist > data.crossroadsMinDistance)
                                {
                                    bestStartDistSq = sqrDist;
                                    bestStartPos = roads[j].points[k];
                                }
                            }
                        }
                    }
                    if (endAtCross && GeneratorUtils.ArrayContainsVector3(roads[j].points, crossRoads[endCrossIdx].position))
                    {
                        for (int k = 0; k < roads[j].points.Length; k++)
                        {
                            if (roads[j].points[k] != roads[i].points[roads[i].points.Length - 1])
                            {
                                float sqrDist = (roads[j].points[k] - roads[i].points[roads[i].points.Length - 2]).sqrMagnitude;
                                if (sqrDist < bestEndDistSq && sqrDist > data.crossroadsMinDistance)
                                {
                                    bestEndDistSq = sqrDist;
                                    bestEndPos = roads[j].points[k];
                                }
                            }
                        }
                    }
                }
                if (startAtCross)
                {
                    roads[i].points[0] = bestStartPos;
                    crossRoads[startCrossIdx].connectionsCount--;
                }
                if (endAtCross)
                {
                    roads[i].points[roads[i].points.Length - 1] = bestEndPos;
                    crossRoads[endCrossIdx].connectionsCount--;
                }
            }
        }

        // PORTED_RVA: 0x8ca7a70
        public void ReconnectRoads()
        {
            int count = roads.Count;
            for (int i = 0; i < count; i++)
            {
                for (int j = 0; j < count; j++)
                {
                    if (i == j)
                    {
                        continue;
                    }
                    bool reconnected = false;
                    if (roads[i].points[0] == roads[j].points[1])
                    {
                        Road newRoad = new Road();
                        newRoad.isBig = roads[j].isBig;
                        newRoad.points = new Vector3[]
                        {
                            roads[i].points[0],
                            roads[j].points[0]
                        };
                        roads.Add(newRoad);
                        List<Vector3> pts = new List<Vector3>(roads[j].points);
                        pts.RemoveAt(0);
                        roads[j].points = pts.ToArray();
                        reconnected = true;
                    }
                    if (roads[i].points[roads[i].points.Length - 1] == roads[j].points[1])
                    {
                        Road newRoad = new Road();
                        newRoad.isBig = roads[j].isBig;
                        newRoad.points = new Vector3[]
                        {
                            roads[i].points[roads[i].points.Length - 1],
                            roads[j].points[0]
                        };
                        roads.Add(newRoad);
                        List<Vector3> pts = new List<Vector3>(roads[j].points);
                        pts.RemoveAt(0);
                        roads[j].points = pts.ToArray();
                        reconnected = true;
                    }
                    if (roads[i].points[0] == roads[j].points[roads[j].points.Length - 2])
                    {
                        Road newRoad = new Road();
                        newRoad.isBig = roads[j].isBig;
                        newRoad.points = new Vector3[]
                        {
                            roads[i].points[0],
                            roads[j].points[roads[j].points.Length - 1]
                        };
                        roads.Add(newRoad);
                        List<Vector3> pts = new List<Vector3>(roads[j].points);
                        pts.RemoveAt(roads[j].points.Length - 1);
                        roads[j].points = pts.ToArray();
                        reconnected = true;
                    }
                    if (roads[i].points[roads[i].points.Length - 1] == roads[j].points[roads[j].points.Length - 2])
                    {
                        Road newRoad = new Road();
                        newRoad.isBig = roads[j].isBig;
                        newRoad.points = new Vector3[]
                        {
                            roads[i].points[roads[i].points.Length - 1],
                            roads[j].points[roads[j].points.Length - 1]
                        };
                        roads.Add(newRoad);
                        List<Vector3> pts = new List<Vector3>(roads[j].points);
                        pts.RemoveAt(roads[j].points.Length - 1);
                        roads[j].points = pts.ToArray();
                    }
                    else if (!reconnected)
                    {
                        for (int k = 1; k < roads[j].points.Length - 1; k++)
                        {
                            if (roads[i].points[0] == roads[j].points[k])
                            {
                                Vector3[] first = new Vector3[k + 1];
                                Vector3[] second = new Vector3[roads[j].points.Length - k];
                                Array.Copy(roads[j].points, 0, first, 0, k + 1);
                                Array.Copy(roads[j].points, k, second, 0, roads[j].points.Length - k);
                                roads[j].points = first;
                                Road newRoad = new Road();
                                newRoad.points = second;
                                newRoad.isBig = roads[j].isBig;
                                roads.Add(newRoad);
                            }
                            if (roads[i].points[roads[i].points.Length - 1] == roads[j].points[k])
                            {
                                Vector3[] first = new Vector3[k + 1];
                                Vector3[] second = new Vector3[roads[j].points.Length - k];
                                Array.Copy(roads[j].points, 0, first, 0, k + 1);
                                Array.Copy(roads[j].points, k, second, 0, roads[j].points.Length - k);
                                roads[j].points = first;
                                Road newRoad = new Road();
                                newRoad.points = second;
                                newRoad.isBig = roads[j].isBig;
                                roads.Add(newRoad);
                            }
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x8ca8c84
        public void PlacePointsUltraV2()
        {
            List<Vector3> smallRoadPoints = new List<Vector3>();
            List<Vector3> bigRoadPoints = new List<Vector3>();
            for (int i = 0; i < roads.Count; i++)
            {
                for (int j = 0; j < roads[i].points.Length; j++)
                {
                    Vector3 pt = roads[i].points[j];
                    bool blockedByCrossroad = false;
                    for (int c = 0; c < crossRoads.Count; c++)
                    {
                        if (crossRoads[c].position == pt)
                        {
                            blockedByCrossroad = true;
                            break;
                        }
                        float minDist = roads[i].isBig ? data.minDistanceFromCrossroadOnBigRoad : data.minDistanceFromCrossroadOnSmallRoad;
                        if (Vector3.Distance(crossRoads[c].position, roads[i].points[j]) < minDist)
                        {
                            blockedByCrossroad = true;
                            break;
                        }
                    }
                    if (pt != finish.position &&
                        pt.z <= (float)(data.locationSize - data.gap) &&
                        pt.x >= (float)data.gap &&
                        pt.z >= (float)data.gap &&
                        pt.x <= (float)(data.locationSize - data.gap) &&
                        pt != start.position &&
                        !blockedByCrossroad)
                    {
                        if (roads[i].isBig)
                        {
                            bigRoadPoints.Add(pt);
                        }
                        else
                        {
                            smallRoadPoints.Add(pt);
                        }
                    }
                }
            }
            points.Clear();
            PlacePointsInRoad(Random.Range(data.bigPointsOnBigRoadMin, data.bigPointsOnBigRoadMax + 1), data.minDistanceFromBigInBigRoad, true, bigRoadPoints, default(Color));
            PlacePointsInRoad(Random.Range(data.bigPointsOnSmallRoadMin, data.bigPointsOnSmallRoadMax + 1), data.minDistanceFromBigInSmallRoad, true, smallRoadPoints, default(Color));
            PlacePointsInRoad(Random.Range(data.smallPointsOnBigRoadMin, data.smallPointsOnBigRoadMax + 1), data.minDistanceFromAnyInBigRoad, false, bigRoadPoints, default(Color));
            PlacePointsInRoad(Random.Range(data.smallPointsOnSmallRoadMin, data.smallPointsOnSmallRoadMax + 1), data.minDistanceFromAnyInSmallRoad, false, smallRoadPoints, default(Color));
        }

        // PORTED_RVA: 0x8cac954
        private void PlacePointsInRoad(int count, float trashHoldDistance, bool size, List<Vector3> pointsList, Color color)
        {
            for (int i = 0; i < count; i++)
            {
                for (int attempt = 0; attempt < 50; attempt++)
                {
                    if (pointsList.Count == 0)
                    {
                        break;
                    }
                    int idx = Random.Range(0, pointsList.Count);
                    Vector3 candidate = pointsList[idx];
                    bool valid = true;
                    for (int j = 0; j < points.Count; j++)
                    {
                        if (Vector3.Distance(points[j].position, candidate) < trashHoldDistance)
                        {
                            valid = false;
                        }
                    }
                    if (valid)
                    {
                        Point p = new Point(size, candidate);
                        p.inRoad = true;
                        bool foundRoad = false;
                        for (int r = 0; r < roads.Count && !foundRoad; r++)
                        {
                            for (int k = 0; k < roads[r].points.Length; k++)
                            {
                                if (roads[r].points[k] == candidate)
                                {
                                    p.inBigRoad = roads[r].isBig;
                                    foundRoad = true;
                                    break;
                                }
                            }
                        }
                        points.Add(p);
                        pointsList.RemoveAt(idx);
                        break;
                    }
                }
            }
        }

        // PORTED_RVA: 0x8ca921c
        public void PrepareRoadsToConnect()
        {
            for (int i = 0; i < points.Count; i++)
            {
                int initialRoadCount = roads.Count;
                bool splitDone = false;
                for (int r = 0; r < initialRoadCount && !splitDone; r++)
                {
                    if (roads[r].points == null || roads[r].points.Length <= 1)
                    {
                        continue;
                    }
                    for (int k = 1; k < roads[r].points.Length - 1; k++)
                    {
                        if (roads[r].points[k] == points[i].position)
                        {
                            List<Vector3> first = new List<Vector3>(k + 1);
                            for (int m = 0; m <= k; m++)
                            {
                                Vector3 pt = roads[r].points[m];
                                if (m == k)
                                {
                                    if (k == 0)
                                    {
                                        pt += (roads[r].points[m] - roads[r].points[1]).normalized * data.roadGapInPoint;
                                    }
                                    else
                                    {
                                        pt -= (roads[r].points[m] - roads[r].points[k - 1]).normalized * data.roadGapInPoint;
                                    }
                                }
                                first.Add(pt);
                            }
                            List<Vector3> second = new List<Vector3>(roads[r].points.Length - k);
                            for (int m = k; m < roads[r].points.Length; m++)
                            {
                                Vector3 pt = roads[r].points[m];
                                if (m == k)
                                {
                                    if (k == roads[r].points.Length - 1)
                                    {
                                        pt += (roads[r].points[k] - roads[r].points[k - 1]).normalized * data.roadGapInPoint;
                                    }
                                    else
                                    {
                                        pt -= (roads[r].points[k] - roads[r].points[k + 1]).normalized * data.roadGapInPoint;
                                    }
                                }
                                second.Add(pt);
                            }
                            int newRoadId = roads.Count;
                            points[i].splitRoadIds = new int[] { r, newRoadId };
                            points[i].splitPointsIds = new int[] { first.Count - 1, 0 };
                            roads[r].points = first.ToArray();
                            Road newRoad = new Road();
                            newRoad.points = second.ToArray();
                            newRoad.isBig = roads[r].isBig;
                            roads.Add(newRoad);
                            points[i].rotationY = Quaternion.LookRotation(second[0] - first[first.Count - 1]).eulerAngles.y;
                            for (int prev = 0; prev < i; prev++)
                            {
                                if (points[prev].splitRoadIds != null && points[prev].splitRoadIds.Length != 0)
                                {
                                    for (int s = 0; s < 2; s++)
                                    {
                                        if (points[prev].splitRoadIds[s] == r && points[prev].splitPointsIds[s] > k)
                                        {
                                            points[prev].splitRoadIds[s] = newRoadId;
                                            points[prev].splitPointsIds[s] -= k;
                                        }
                                    }
                                }
                            }
                            splitDone = true;
                            break;
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x8caa074
        private void RefillRoads()
        {
            for (int i = 0; i < roads.Count; i++)
            {
                if (roads[i].points.Length == 2)
                {
                    Vector3 a = roads[i].points[0];
                    Vector3 b = roads[i].points[1];
                    roads[i].points = new Vector3[]
                    {
                        a,
                        Vector3.Lerp(a, b, 0.35f),
                        Vector3.Lerp(a, b, 0.65f),
                        b
                    };
                }
            }
        }

        // PORTED_RVA: 0x8caa280
        public void PrepareCrossroadsPoints()
        {
            for (int i = 0; i < crossRoads.Count; i++)
            {
                List<int> roadIds = new List<int>(crossRoads[i].connectionsCount);
                List<int> roadSubids = new List<int>(crossRoads[i].connectionsCount);
                for (int r = 0; r < roads.Count; r++)
                {
                    for (int k = 0; k < roads[r].points.Length; k++)
                    {
                        if (roads[r].points[k] == crossRoads[i].position)
                        {
                            roadIds.Add(r);
                            roadSubids.Add(k);
                        }
                    }
                }
                crossRoads[i].roadIds = roadIds.ToArray();
                crossRoads[i].roadSubids = roadSubids.ToArray();
            }
            for (int i = 0; i < crossRoads.Count; i++)
            {
                if (crossRoads[i].connectionsCount == 2)
                {
                    continue;
                }
                for (int c = 0; c < crossRoads[i].connectionsCount; c++)
                {
                    int neighborIdx = crossRoads[i].roadSubids[c] == 0 ? 1 : crossRoads[i].roadSubids[c] - 1;
                    int roadId = crossRoads[i].roadIds[c];
                    int subId = crossRoads[i].roadSubids[c];
                    roads[roadId].points[subId] = Vector3.Lerp(roads[roadId].points[subId], roads[roadId].points[neighborIdx], 0.5f);
                }
            }
        }

        // PORTED_RVA: 0x8caa8e4
        public void RotateCrossroadsNeural()
        {
            for (int i = 0; i < crossRoads.Count; i++)
            {
                if (crossRoads[i].connectionsCount != 3 && crossRoads[i].connectionsCount != 4)
                {
                    continue;
                }
                float bestTotalDist = data.locationSize * data.locationSize * 4;
                int[] bestPerm = new int[crossRoads[i].connectionsCount];
                float bestAngle = -1f;
                for (float angle = 0f; angle < 360f; angle += data.crossroadsRotationStep)
                {
                    Vector3[] anchors;
                    if (crossRoads[i].connectionsCount == 4)
                    {
                        anchors = new Vector3[4];
                        anchors[0] = crossRoads[i].position + Quaternion.Euler(0f, angle, 0f) * new Vector3(4f, 0f, 0f);
                        anchors[1] = crossRoads[i].position + Quaternion.Euler(0f, angle, 0f) * new Vector3(-4f, 0f, 0f);
                        anchors[2] = crossRoads[i].position + Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, 4f);
                        anchors[3] = crossRoads[i].position + Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, -4f);
                    }
                    else
                    {
                        anchors = new Vector3[3];
                        anchors[0] = crossRoads[i].position + Quaternion.Euler(0f, angle, 0f) * new Vector3(4f, 0f, 0f);
                        anchors[1] = crossRoads[i].position + Quaternion.Euler(0f, angle, 0f) * new Vector3(-4f, 0f, 0f);
                        anchors[2] = crossRoads[i].position + Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, 4f);
                    }
                    float bestAngleDist = float.MaxValue;
                    int[] bestAnglePerm = null;
                    if (crossRoads[i].connectionsCount == 3)
                    {
                        for (int a = 0; a < 3; a++)
                        {
                            for (int b = 0; b < 3; b++)
                            {
                                if (b == a)
                                {
                                    continue;
                                }
                                for (int c = 0; c < 3; c++)
                                {
                                    if (c == a || c == b)
                                    {
                                        continue;
                                    }
                                    int[] perm = new int[] { a, b, c };
                                    float sum = 0f;
                                    for (int k = 0; k < 3; k++)
                                    {
                                        Vector3 rp = roads[crossRoads[i].roadIds[k]].points[crossRoads[i].roadSubids[k]];
                                        sum += (anchors[perm[k]] - rp).sqrMagnitude;
                                    }
                                    if (sum < bestAngleDist)
                                    {
                                        bestAngleDist = sum;
                                        bestAnglePerm = perm;
                                    }
                                }
                            }
                        }
                    }
                    else if (crossRoads[i].connectionsCount == 4)
                    {
                        for (int a = 0; a < 4; a++)
                        {
                            for (int b = 0; b < 4; b++)
                            {
                                if (b == a)
                                {
                                    continue;
                                }
                                for (int c = 0; c < 4; c++)
                                {
                                    if (c == a || c == b)
                                    {
                                        continue;
                                    }
                                    for (int d = 0; d < 4; d++)
                                    {
                                        if (d == c || d == a || d == b)
                                        {
                                            continue;
                                        }
                                        int[] perm = new int[] { a, b, c, d };
                                        float sum = 0f;
                                        for (int k = 0; k < 4; k++)
                                        {
                                            Vector3 rp = roads[crossRoads[i].roadIds[k]].points[crossRoads[i].roadSubids[k]];
                                            sum += (anchors[perm[k]] - rp).sqrMagnitude;
                                        }
                                        if (sum < bestAngleDist)
                                        {
                                            bestAngleDist = sum;
                                            bestAnglePerm = perm;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (bestAngleDist < bestTotalDist)
                    {
                        bestTotalDist = bestAngleDist;
                        bestAngle = angle;
                        bestPerm = bestAnglePerm;
                    }
                }
                if (bestAngle != -1f)
                {
                    crossRoads[i].rotation = bestAngle;
                    crossRoads[i].crossConnections = bestPerm;
                }
            }
        }

        // PORTED_RVA: 0x8cab214
        public void ClearPoints()
        {
            for (int i = points.Count - 1; i >= 0; i--)
            {
                if (!points[i].inRoad)
                {
                    points.RemoveAt(i);
                }
            }
        }

        // PORTED_RVA: 0x8cab2d4
        public void AttachPointsToRoads()
        {
            for (int i = 0; i < points.Count; i++)
            {
                if (points[i] == finish || points[i] == start)
                {
                    continue;
                }
                float bestDistSq = data.locationSize * data.locationSize;
                int bestRoad = -1;
                int bestPoint = -1;
                for (int r = 0; r < roads.Count; r++)
                {
                    for (int k = 0; k < roads[r].points.Length; k++)
                    {
                        float sqrDist = (roads[r].points[k] - points[i].position).sqrMagnitude;
                        if (sqrDist < bestDistSq)
                        {
                            bestDistSq = sqrDist;
                            bestRoad = r;
                            bestPoint = k;
                        }
                    }
                }
                if (bestRoad != -1)
                {
                    points[i].position = roads[bestRoad].points[bestPoint];
                }
            }
        }

        // PORTED_RVA: 0x8cab544
        private void FixRoads()
        {
            for (int i = 0; i < roads.Count; i++)
            {
                if (roads[i].points.Length == 3)
                {
                    Vector3[] oldPoints = roads[i].points;
                    roads[i].points = new Vector3[]
                    {
                        oldPoints[0],
                        (oldPoints[0] + oldPoints[1]) * 0.5f,
                        oldPoints[1],
                        (oldPoints[1] + oldPoints[2]) * 0.5f,
                        oldPoints[2]
                    };
                }
            }
        }

        // PORTED_RVA: 0x8cab848
        public void SetSubSeeds()
        {
            for (int i = 0; i < points.Count; i++)
            {
                points[i].subSeed = Random.Range(int.MinValue, int.MaxValue);
            }
        }

        // PORTED_RVA: 0x8cab8f0
        public void MoveBySeed()
        {
            if (seed == 1585603142)
            {
                points[1].position = new Vector3(69.2f, 0f, 64.4f);
                points[6].position = new Vector3(321.8f, 0f, 96.5f);
            }
            if (seed == 900668512)
            {
                points[0].position = new Vector3(233.28f, 0f, 156.36f);
            }
        }

        // PORTED_RVA: 0x8cabf14
        public void SetDecorPointsOnRoad(System.Random random)
        {
            roadObstaclePoints = new List<RoadObstaclePoint>();
            microPoints = new List<RoadObstaclePoint>();
            for (int i = 0; i < roads.Count; i++)
            {
                for (int j = 0; j < roads[i].points.Length - 1; j++)
                {
                    float dist = Vector3.Distance(roads[i].points[j], roads[i].points[j + 1]);
                    float step = data.obstacleStep;
                    float horizontalSize = roads[i].isBig ? data.bigRoadHorizontalSize : data.smallRoadHorizontalSize;
                    float startOffset = j == 0 ? data.obstacleMarginFromSectionStart : step;
                    float endT = j == roads[i].points.Length - 2 ? 1f - data.obstacleMarginFromSectionEnd / dist : 1f;
                    float t = startOffset / dist;
                    float stepT = step / dist;
                    while (t < endT)
                    {
                        if (Random.value < data.obstacleFillRatio)
                        {
                            float jitterT = Mathf.Clamp01(t + stepT * (Random.value - 0.5f));
                            Vector3 cross = GeneratorUtils.GetCross(roads[i].points[j], roads[i].points[j + 1]);
                            int sign = Random.Range(0, 2) * 2 - 1;
                            float offsetScale = Random.value;
                            float rot = Random.value;
                            int subSeed = Random.Range(int.MinValue, int.MaxValue);
                            Vector3 pos = Vector3.Lerp(roads[i].points[j], roads[i].points[j + 1], jitterT) + cross * sign * horizontalSize * offsetScale;
                            roadObstaclePoints.Add(new RoadObstaclePoint(pos, rot, subSeed, roads[i].isBig));
                        }
                        else if (Random.value < data.micropointsFillRatio)
                        {
                            Vector3 dir = (roads[i].points[j + 1] - roads[i].points[j]).normalized;
                            float rotY = Quaternion.FromToRotation(dir, Vector3.forward).eulerAngles.y;
                            int subSeed = Random.Range(int.MinValue, int.MaxValue);
                            Vector3 pos = Vector3.Lerp(roads[i].points[j], roads[i].points[j + 1], Mathf.Clamp01(t));
                            RoadObstaclePoint micro = new RoadObstaclePoint(pos, rotY, subSeed, roads[i].isBig);
                            if (pos.x > 0f && pos.z > 0f && pos.x < (float)data.locationSize && pos.z < (float)data.locationSize)
                            {
                                microPoints.Add(micro);
                            }
                        }
                        t += stepT;
                    }
                }
            }
            if (roadObstaclePoints.Count > 0)
            {
                GeneratorUtils.Shuffle(roadObstaclePoints, random);
            }
            if (microPoints.Count > 0)
            {
                GeneratorUtils.Shuffle(microPoints, random);
            }
        }

        // PORTED_RVA: 0x8cacebc
        public void GenerateDecorPoints(NativeArray<bool> map, int size)
        {
            decorPoints = new List<Vector3>();
            for (int i = 0; i < data.decorIterationsNum; i++)
            {
                int x = Random.Range(0, data.locationSize);
                int z = Random.Range(0, data.locationSize);
                if (!map[x + z * size])
                {
                    decorPoints.Add(new Vector3(x, 0f, z));
                }
            }
        }

        // PORTED_RVA: 0x8cad03c
        public static void PrepareHeightMap(NativeArray<bool> heightMap, int resolutionX, int resolutionY, int subsize = 3)
        {
            NativeArray<bool> result = new NativeArray<bool>(resolutionX * resolutionY, Allocator.TempJob);
            new PrepareHeightMapJob
            {
                SourceHeightMap = heightMap,
                ResultHeightMap = result,
                ResolutionX = resolutionX,
                ResolutionY = resolutionY,
                Subsize = subsize
            }.Schedule(resolutionX * resolutionY, 8).Complete();
            result.CopyTo(heightMap);
            result.Dispose();
        }

        // PORTED_RVA: 0x8cad174
        public static void DilateEdges(NativeArray<bool> heightMap, int resolutionX, int resolutionY)
        {
            bool[] buffer = ArrayPool<bool>.Shared.Rent(resolutionX * resolutionY);
            for (int i = 0; i < heightMap.Length; i++)
            {
                int y = i / resolutionX;
                int x = i % resolutionX;
                buffer[i] = heightMap[i];
                if (x < 10 || x > resolutionX - 10 || y < 10 || y > resolutionY - 10)
                {
                    if (x > 0 && heightMap[i - 1])
                    {
                        buffer[i] = true;
                    }
                    if (x < resolutionX - 1 && heightMap[i + 1])
                    {
                        buffer[i] = true;
                    }
                    if (y > 0 && heightMap[i - resolutionX])
                    {
                        buffer[i] = true;
                    }
                    if (y < resolutionY - 1 && heightMap[i + resolutionX])
                    {
                        buffer[i] = true;
                    }
                }
            }
            buffer.AsSpan(0, heightMap.Length).CopyTo(heightMap.AsSpan());
            ArrayPool<bool>.Shared.Return(buffer);
        }

        // PORTED_RVA: 0x8cad4d4
        public sbyte[] HeightSecondPostProcess(sbyte[] heights, int resolutionX, int resolutionY)
        {
            sbyte[] result = (sbyte[])heights.Clone();
            for (int y = 1; y < resolutionY - 1; y++)
            {
                for (int x = 1; x < resolutionX - 1; x++)
                {
                    int idx = y * resolutionX + x;
                    if (heights[idx] == 0 &&
                        (heights[(y - 1) * resolutionX + x] != 0 ||
                         heights[(y + 1) * resolutionX + x] != 0 ||
                         heights[idx - 1] != 0 ||
                         heights[idx + 1] != 0))
                    {
                        result[idx] = 1;
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x8cad650
        public sbyte[] CrutchHeightPostProcess(sbyte[] heights, int resolutionX, int resolutionY)
        {
            sbyte[] result = (sbyte[])heights.Clone();
            for (int y = 0; y < resolutionY; y++)
            {
                for (int x = 0; x < resolutionX; x++)
                {
                    if ((x < 10 && y < 10) || (x > resolutionX - 10 && y > resolutionY - 10))
                    {
                        int idx = y * resolutionX + x;
                        if (result[idx] != 127 && result[idx] != -128 && result[idx] != 0)
                        {
                            result[idx] = 0;
                        }
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x8cad770
        public static sbyte[] ApplyRadiantNoise(sbyte[] heightmap, sbyte[] noiseTexture, int width, int height, float blendFactor)
        {
            float clampedBlend = Mathf.Clamp01(blendFactor);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int idx = y * width + x;
                    float angle = (float)(noiseTexture[idx] + 128) / 255f * (Mathf.PI * 2f);
                    float u = (float)x + Mathf.Cos(angle);
                    float v = (float)y + Mathf.Sin(angle);
                    float sampled = GetBilinearInterpolatedValue(heightmap, width, height, u, v);
                    float blended = Mathf.Lerp((float)heightmap[idx], sampled, clampedBlend);
                    noiseTexture[idx] = (sbyte)Mathf.Clamp(Mathf.RoundToInt(blended), -128, 127);
                }
            }
            return noiseTexture;
        }

        // PORTED_RVA: 0x8cad9f0
        private static float GetBilinearInterpolatedValue(sbyte[] map, int width, int height, float u, float v)
        {
            int x0 = (int)u;
            int y0 = (int)v;
            int cx0 = Mathf.Clamp(x0, 0, width - 1);
            int cx1 = Mathf.Clamp(x0 + 1, 0, width - 1);
            int cy0 = Mathf.Clamp(y0, 0, height - 1);
            int cy1 = Mathf.Clamp(y0 + 1, 0, height - 1);
            float tx = Mathf.Clamp01(u - (float)x0);
            float ty = Mathf.Clamp01(v - (float)y0);
            float top = Mathf.Lerp((float)map[cy0 * width + cx0], (float)map[cy0 * width + cx1], tx);
            float bottom = Mathf.Lerp((float)map[cy1 * width + cx0], (float)map[cy1 * width + cx1], tx);
            return Mathf.Lerp(top, bottom, ty);
        }

        // PORTED_RVA: 0x8cadb48
        public static List<Vector3> GeneratePointsInZone(Vector3[] shape, int seed, int subseed, float density, float destroyfactor, float shiftTolerance, float BorderFillingInset, float BorderFillingOffset)
        {
            return GeneratePointsInZone(new List<Vector3>(shape), seed, subseed, density, destroyfactor, shiftTolerance, BorderFillingInset, BorderFillingOffset);
        }

        // PORTED_RVA: 0x8cadc18
        public static List<Vector3> GeneratePointsInZone(IList<Vector3> shape, int seed, int subseed, float density, float destroyfactor, float shiftTolerance, float BorderFillingInset, float BorderFillingOffset)
        {
            System.Random random = new System.Random(seed + subseed * 12);
            if (BorderFillingOffset > 0f)
            {
                shape = ExpanseShape(shape, BorderFillingOffset);
            }
            float minX = 9999f;
            float maxX = -9999f;
            float minZ = 9999f;
            float maxZ = -9999f;
            for (int i = 0; i < shape.Count; i++)
            {
                if (shape[i].x < minX)
                {
                    minX = shape[i].x;
                }
                if (shape[i].z < minZ)
                {
                    minZ = shape[i].z;
                }
                if (shape[i].x > maxX)
                {
                    maxX = shape[i].x;
                }
                if (shape[i].z > maxZ)
                {
                    maxZ = shape[i].z;
                }
            }
            List<Vector3> result = ListPool<Vector3>.Get();
            float step = 1f / density;
            float borderDistSq = BorderFillingInset * BorderFillingInset + BorderFillingOffset * BorderFillingOffset;
            for (float x = minX; x <= maxX; x += step)
            {
                for (float z = minZ; z <= maxZ; z += step)
                {
                    float px = x + Mathf.Cos(z) * step * shiftTolerance;
                    float pz = z + Mathf.Sin(x) * step * shiftTolerance;
                    Vector3 candidate = new Vector3(px, 0f, pz);
                    bool nearBorder = false;
                    for (int i = 0; i < shape.Count; i++)
                    {
                        Vector3 a = shape[i];
                        Vector3 b = shape[(i + 1) % shape.Count];
                        Vector3 ab = b - a;
                        float t = Mathf.Clamp01(Vector3.Dot(candidate - a, ab) / ab.sqrMagnitude);
                        Vector3 closest = a + ab * t;
                        if ((closest - candidate).sqrMagnitude < borderDistSq)
                        {
                            nearBorder = true;
                            break;
                        }
                    }
                    bool inside = IsPointInPolygon(candidate, shape);
                    if (nearBorder && inside)
                    {
                        result.Add(candidate);
                    }
                }
            }
            for (int i = result.Count - 1; i >= 0; i--)
            {
                if (random.NextDouble() < (double)destroyfactor)
                {
                    result.RemoveAt(i);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x8cae5bc
        private static IList<Vector3> ExpanseShape(IList<Vector3> shape, float margin)
        {
            IList<Vector3> expanded = ListPool<Vector3>.Get();
            for (int i = 0; i < shape.Count; i++)
            {
                Vector3 prevDir = (shape[i] - shape[(i + shape.Count - 1) % shape.Count]).normalized;
                Vector3 prevNormal = -Vector3.Cross(prevDir, Vector3.up);
                Vector3 nextDir = (shape[(i + 1) % shape.Count] - shape[i]).normalized;
                Vector3 nextNormal = -Vector3.Cross(nextDir, Vector3.up);
                Vector3 avgNormal = ((prevNormal + nextNormal) * 0.5f).normalized;
                expanded.Add(shape[i] + avgNormal * margin);
            }
            return expanded;
        }

        // PORTED_RVA: 0x8caed78
        private static bool IsPointInPolygon(Vector3 point, IList<Vector3> polygonVertices)
        {
            bool inside = false;
            int j = polygonVertices.Count - 1;
            for (int i = 0; i < polygonVertices.Count; i++)
            {
                if ((polygonVertices[i].z > point.z) != (polygonVertices[j].z > point.z) &&
                    point.x < (polygonVertices[j].x - polygonVertices[i].x) * (point.z - polygonVertices[i].z) / (polygonVertices[j].z - polygonVertices[i].z) + polygonVertices[i].x)
                {
                    inside = !inside;
                }
                j = i;
            }
            return inside;
        }

        // PORTED_RVA: 0x8caefd0
        public static void DrawPolygonScanline(sbyte[] grid, int resolution, List<Vector3> polygon, sbyte fillValue)
        {
            if (polygon.Count < 3)
            {
                return;
            }
            int half = resolution / 2;
            int minX = resolution - 1;
            int maxX = 0;
            int minY = resolution - 1;
            int maxY = 0;
            for (int i = 0; i < polygon.Count; i++)
            {
                int x = Mathf.Clamp(Mathf.RoundToInt(polygon[i].x + (float)half), 0, resolution - 1);
                int y = Mathf.Clamp(Mathf.RoundToInt(polygon[i].z + (float)half), 0, resolution - 1);
                if (x < minX)
                {
                    minX = x;
                }
                if (x > maxX)
                {
                    maxX = x;
                }
                if (y < minY)
                {
                    minY = y;
                }
                if (y > maxY)
                {
                    maxY = y;
                }
            }
            List<float> intersections = new List<float>();
            for (int y = minY; y <= maxY; y++)
            {
                intersections.Clear();
                int j = polygon.Count - 1;
                for (int i = 0; i < polygon.Count; i++)
                {
                    float yi = polygon[i].z + (float)half;
                    float yj = polygon[j].z + (float)half;
                    if ((yi < (float)y && yj >= (float)y) || (yj < (float)y && yi >= (float)y))
                    {
                        float xi = polygon[i].x + (float)half;
                        float xj = polygon[j].x + (float)half;
                        float x = xi + ((float)y - yi) / (yj - yi) * (xj - xi);
                        intersections.Add(x);
                    }
                    j = i;
                }
                intersections.Sort();
                for (int i = 0; i < intersections.Count; i += 2)
                {
                    if (i + 1 >= intersections.Count)
                    {
                        break;
                    }
                    int xStart = Mathf.RoundToInt(intersections[i]);
                    int xEnd = Mathf.RoundToInt(intersections[i + 1]);
                    if (xStart < minX)
                    {
                        xStart = minX;
                    }
                    if (xEnd > maxX)
                    {
                        xEnd = maxX;
                    }
                    xStart = Mathf.Max(0, xStart);
                    xEnd = Mathf.Min(resolution - 1, xEnd);
                    for (int x = xStart; x <= xEnd; x++)
                    {
                        grid[y * resolution + x] = fillValue;
                    }
                }
            }
        }
    }
}
