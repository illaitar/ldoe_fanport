// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.RoomBorderLine
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Either;
using TMPro;
using UnityEngine;

namespace Assets.Core.Models.Builder.Rooms
{
    public class RoomBorderLine
    {
        private const int _accuracy = 5;
        private static readonly Vector3 _rightUp = new Vector3(1f, 0f, 1f);
        private static readonly Vector3 _rightDown = new Vector3(1f, 0f, -1f);
        private static readonly Vector3 _leftDown = new Vector3(-1f, 0f, -1f);

        // PORTED_RVA: 0x5eb3e44
        public int CornersCount => Corners.Count;

        // PORTED_RVA: 0x5eb3e8c
        public List<Vector3> Corners { get; }

        // PORTED_RVA: 0x5eb3e94
        public List<CornerDirection> CornersDirection { get; }

        // PORTED_RVA: 0x5eb3e9c
        public List<bool> IsCornerConcaveDownward { get; }

        // PORTED_RVA: 0x5eb3ea4
        public RoomBorderLine(List<Vector3> rawPoints, List<Vector3> rawDirections)
        {
            var cornerPoints = GetCornerPoints(rawPoints, rawDirections);
            Corners = cornerPoints.Item1;
            CornersDirection = ConvertVectorDirectionToEnum(cornerPoints.Item2);
            IsCornerConcaveDownward = CalcIsCornerDownward(Corners, CornersDirection);
        }

        // PORTED_RVA: 0x5eb4338
        private List<CornerDirection> ConvertVectorDirectionToEnum(List<Vector3> vectorDirections)
        {
            var result = new List<CornerDirection>(vectorDirections.Count);
            foreach (var direction in vectorDirections)
            {
                if (AreEqual(direction, _rightUp))
                {
                    result.Add(CornerDirection.RightUp);
                }
                else if (AreEqual(direction, _rightDown))
                {
                    result.Add(CornerDirection.RightDown);
                }
                else if (AreEqual(direction, _leftDown))
                {
                    result.Add(CornerDirection.LeftDown);
                }
                else
                {
                    result.Add(CornerDirection.LeftUp);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x5eb471c
        private List<bool> CalcIsCornerDownward(List<Vector3> corners, List<CornerDirection> directions)
        {
            var result = new List<bool>(corners.Count);
            for (int i = 0; i < corners.Count; i++)
            {
                int prevIndex = (i == 0 ? corners.Count : i) - 1;
                int nextIndex = (i + 1) % corners.Count;
                var prev = corners[prevIndex];
                var next = corners[nextIndex];
                float midX = prev.x + (next.x - prev.x) * 0.5f;
                float midZ = prev.z + (next.z - prev.z) * 0.5f;

                switch (directions[i])
                {
                    case CornerDirection.LeftUp:
                        result.Add(corners[i].z < midZ && corners[i].x > midX);
                        break;
                    case CornerDirection.RightUp:
                        result.Add(corners[i].z < midZ && corners[i].x < midX);
                        break;
                    case CornerDirection.LeftDown:
                        result.Add(corners[i].z > midZ && corners[i].x > midX);
                        break;
                    case CornerDirection.RightDown:
                        result.Add(corners[i].z > midZ && corners[i].x < midX);
                        break;
                }
            }

            return result;
        }

        // PORTED_RVA: 0x5eb3f30
        private ValueTuple<List<Vector3>, List<Vector3>> GetCornerPoints(List<Vector3> rawPoints, List<Vector3> rawDirections)
        {
            var corners = new List<Vector3>();
            var directions = new List<Vector3>();
            var nextCorner = FindNextCornerPoint(rawDirections, 0);
            while (nextCorner.IsRight)
            {
                int index = nextCorner.AsRight;
                var point = rawPoints[index];
                if (corners.Count > 0 && TMPro_ExtensionMethods.Compare(corners[0], point, _accuracy))
                {
                    break;
                }

                corners.Add(point);
                directions.Add(rawDirections[index]);
                nextCorner = FindNextCornerPoint(rawDirections, (index + 1) % rawPoints.Count);
            }

            return (corners, directions);
        }

        // PORTED_RVA: 0x5eb4a20
        private IEither<bool, int> FindNextCornerPoint(List<Vector3> directions, int currentPointIndex)
        {
            if (Math.Abs(directions[currentPointIndex].sqrMagnitude - 1f) > 0.01)
            {
                return new Right<bool, int>(currentPointIndex);
            }

            for (int i = 1; i < directions.Count; i++)
            {
                int nextIndex = (currentPointIndex + i) % directions.Count;
                if (Math.Abs(directions[nextIndex].sqrMagnitude - 1f) > 0.01)
                {
                    return new Right<bool, int>(nextIndex);
                }
            }

            return new Left<bool, int>(false);
        }

        // PORTED_RVA: 0x5eb49b0
        private bool AreEqual(Vector3 v1, Vector3 v2)
        {
            return (int)(v1.x * _accuracy) == (int)(v2.x * _accuracy) &&
                   (int)(v1.y * _accuracy) == (int)(v2.y * _accuracy) &&
                   (int)(v1.z * _accuracy) == (int)(v2.z * _accuracy);
        }
    }
}
