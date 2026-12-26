// PORTED_CLASS: Client.Game.Battle.Location.Roads.SurfaceRoadsController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Location;
using Client.Game.Battle.Location.Roads.Grid;
using Common.ReactCore;
using UnityEngine;

namespace Client.Game.Battle.Location.Roads
{
    public sealed class SurfaceRoadsController : BaseCoreController, IRoadsController, IController
    {
        private readonly SurfaceRoadsDescription _description;
        private readonly LocationDescription _locationDescription;
        private readonly Vector2Int _worldSize;
        private ByteRoadsGrid _grid;

        // PORTED_RVA: 0x5257140
        public IRoadsDescription Description => _description;

        // PORTED_RVA: 0x5257148
        public SurfaceRoadsController(SurfaceRoadsDescription description, LocationDescription locationDescription)
        {
            _description = description;
            _locationDescription = locationDescription;
            _worldSize = RoadsHelper.CalculateWorldSize(locationDescription);
        }

        // PORTED_RVA: 0x525719c
        protected override void OnActivate()
        {
            int perChunk = _description.CountGridElementsInLinePerChunk;
            _grid = new ByteRoadsGrid(
                _worldSize,
                perChunk * _locationDescription.ChunksCountX,
                _locationDescription.ChunksCountZ * perChunk,
                _description.AlphaValueToSurfaceCodeBorders);
        }

        // PORTED_RVA: 0x5257324
        public void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x5257328
        public bool HasTraceInPosition(int traceId, Vector3 position)
        {
            return _grid.TryGetElement(position, out byte element) && element == traceId;
        }

        // PORTED_RVA: 0x5257370
        public bool HasAnyTraceInPosition(HashSet<int> traces, Vector3 position)
        {
            return _grid.TryGetElement(position, out byte element) && element != 0;
        }

        // PORTED_RVA: 0x52573ac
        public string GetTraceIdInPosition(Vector3 position)
        {
            if (_grid.TryGetElement(position, out byte element) && _description.SurfaceCodeToId.TryGetValue(element, out string id))
            {
                return id;
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x52574d8
        public void DrawIndex(Vector3 position, byte traceId)
        {
            int index = _grid.GetNearestIndex1D(position);
            _grid[index] = traceId;
        }

        // PORTED_RVA: 0x5257584
        public void DrawBrush(Vector3 position, float radius, float brushStrength, byte channelMask, int traceId, bool isDestructible, double overrideDuration = -1d, bool isCustomTexture = false, int traceTextureId = 0)
        {
            byte clampedId = (byte)Math.Min((uint)traceId, 256u);
            _grid.DrawBrush(position, radius, clampedId, false);
        }

        // PORTED_RVA: 0x5257840
        public void EraseBrush(Vector3 position, float radius, float brushStrength, byte channelMask, int traceId = 0, bool removeAllTraces = false, bool isCustomTexture = false, int traceTextureId = 0)
        {
            byte clampedId = (byte)Math.Min((uint)traceId, 256u);
            _grid.DrawBrush(position, radius, clampedId, true);
        }

        // PORTED_RVA: 0x5257864
        public void ClearBrush(Vector3 position, float radius, byte channelMask, bool isCustomTexture = false, int traceTextureId = 0)
        {
            _grid.DrawBrush(position, radius, 0, true);
        }

        // PORTED_RVA: 0x5257880
        public void EraseAll(ChannelMask channelMask)
        {
            _grid.EraseAll();
        }

        // PORTED_RVA: 0x52578dc
        public void LerpTracesTexture(float lerpCoefficient, byte channelsMask, bool useNormalizedMorphing = false)
        {
        }

        // PORTED_RVA: 0x52578e0
        public void DrawTexture(Texture2D texture, Vector2 position, Quaternion rotation, Vector2 size)
        {
            _grid.ApplyTextureToGrid(texture, position, rotation, size);
        }

        // PORTED_RVA: 0x5257ca4
        protected override void OnDeactivate()
        {
        }

        // PORTED_RVA: 0x5257ca8
        public void DrawGizmos()
        {
            _grid.DrawGizmos();
        }
    }
}
