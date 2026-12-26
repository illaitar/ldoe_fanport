// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.RoomWall
using System;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Models.Builder.Building;
using UnityEngine;

namespace Assets.Core.Models.Builder.Rooms
{
    public class RoomWall
    {
        private readonly IRoom _room;
        private ValueTuple<Vector3, Vector3> _edges;
        private bool _inited;
        private Vector3 _wallCenterPosition;

        // PORTED_RVA: 0x5ebc1a0
        public int X => BuilderWall.X;

        // PORTED_RVA: 0x5ebc244
        public int Y => BuilderWall.Y;

        // PORTED_RVA: 0x5ebc2e8
        public IGradableBuilding BuilderWall { get; }

        // PORTED_RVA: 0x5ebc2f0
        // PORTED_RVA: 0x5ebc2fc
        public Vector3 OutlineOffsetVector { get; private set; }

        // PORTED_RVA: 0x5ebc308
        public RoomWall(IRoom room, IGradableBuilding wall)
        {
            _room = room;
            BuilderWall = wall;
        }

        // PORTED_RVA: 0x5ebc34c
        public void CalculateInsideRoomVector(IBuilderModel builderModel)
        {
            OutlineOffsetVector = GetInsideRoomOrientation(builderModel);
        }

        // PORTED_RVA: 0x5ebc368
        private Vector3 GetInsideRoomOrientation(IBuilderModel builderModel)
        {
            int y = BuilderWall.Y;
            for (int i = 0; i < 2; i++)
            {
                var coords = builderModel.WallToFoundationCoords(X, Y, i);
                if (_room.ContainsPosition(coords.Item1, coords.Item2))
                {
                    if (y % 2 == 1)
                    {
                        if (i == 0)
                        {
                            return Vector3.right;
                        }

                        if (i == 1)
                        {
                            return Vector3.left;
                        }
                    }
                    else
                    {
                        if (i == 0)
                        {
                            return Vector3.forward;
                        }

                        if (i == 1)
                        {
                            return Vector3.back;
                        }
                    }
                }
            }

            return Vector3.zero;
        }

        // PORTED_RVA: 0x5ebc6c8
        public ValueTuple<Vector3, Vector3> GetWallEdges(BuilderGridWall builderGridWall)
        {
            if (!_inited)
            {
                _edges = CalculateEdges(builderGridWall);
            }

            return _edges;
        }

        // PORTED_RVA: 0x5ebc720
        private ValueTuple<Vector3, Vector3> CalculateEdges(BuilderGridWall builderGridWall)
        {
            var coords = new BuilderCellCoords(BuilderWall.X, BuilderWall.Y);
            _wallCenterPosition = builderGridWall.GetGridCellPosition(coords);
            if (BuilderWall.Y % 2 == 1)
            {
                return (_wallCenterPosition + Vector3.back, _wallCenterPosition + Vector3.forward);
            }

            return (_wallCenterPosition + Vector3.right, _wallCenterPosition + Vector3.left);
        }

        // PORTED_RVA: 0x5ebca38
        public bool HasJointPoint(RoomWall otherWall)
        {
            if (BuilderWall.X != otherWall.BuilderWall.X && BuilderWall.Y != otherWall.BuilderWall.Y)
            {
                return Math.Abs(BuilderWall.X - otherWall.BuilderWall.X) == 1 &&
                       Math.Abs(BuilderWall.Y - otherWall.BuilderWall.Y) == 1;
            }

            if (BuilderWall.Y == otherWall.BuilderWall.Y && BuilderWall.Y % 2 == 0)
            {
                return Math.Abs(BuilderWall.X - otherWall.BuilderWall.X) == 2;
            }

            if (BuilderWall.X == otherWall.BuilderWall.X && BuilderWall.X % 2 == 0)
            {
                return Math.Abs(BuilderWall.Y - otherWall.BuilderWall.Y) == 2;
            }

            return false;
        }

        // PORTED_RVA: 0x5ebd26c
        public bool TryGetEdgesNextToLastPoint(BuilderGridWall builderGridWall, Vector3 lastPoint, out ValueTuple<Vector3, Vector3> edges)
        {
            edges = GetWallEdges(builderGridWall);
            if (edges.Item1 == lastPoint)
            {
                return true;
            }

            if (edges.Item2 == lastPoint)
            {
                edges = (edges.Item2, edges.Item1);
                return true;
            }

            return false;
        }
    }
}
