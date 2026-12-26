// PORTED_CLASS: Client.Game.Battle.Location.Roads.SimpleRoadsController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Avatar;
using Assets.Core.Models.Location;
using Client.Game.Battle.Location.Roads.TracesDrawer;
using Client.Game.Battle.Location.Roads.TracesLifetime;
using Common.ReactCore;
using Framework.Legacy.Core.Either;
using UnityEngine;

namespace Client.Game.Battle.Location.Roads
{
    public class SimpleRoadsController : BaseCoreController, IRoadsController, IController
    {
        private readonly GameManager _manager;
        private readonly SimpleRoadsDescription _roadsDescription;
        private readonly LocationDescription _locationDescription;
        private readonly Vector2Int _worldSize;
        private readonly float _increasingRatio;
        private readonly TracesDrawer.TracesDrawer _tracesDrawer;
        private readonly ITracesLifetimeController _tracesLifetimeController;

        // PORTED_RVA: 0x525641c
        public IRoadsDescription Description => _roadsDescription;

        // PORTED_RVA: 0x5256424
        public SimpleRoadsController(GameManager manager, SimpleRoadsDescription roadsDescription, LocationDescription locationDescription, Camera camera)
        {
            _manager = manager;
            _roadsDescription = roadsDescription;
            _locationDescription = locationDescription;
            _worldSize = RoadsHelper.GetWorldSize(roadsDescription.TracesDrawerDescription, locationDescription);
            _increasingRatio = RoadsHelper.GetWorldSizeToLocationSizeRatio(roadsDescription.TracesDrawerDescription, locationDescription);
            bool useAdditional = _roadsDescription.UseAdditionalChannelsForTraces;
            TextureFormat textureFormat = useAdditional ? TextureFormat.RGBAHalf : TextureFormat.RGBA32;
            RenderTextureFormat renderTextureFormat = useAdditional ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32;
            _tracesDrawer = new TracesDrawer.TracesDrawer(_manager, camera, _roadsDescription.TracesDrawerDescription, _worldSize, _increasingRatio, textureFormat, renderTextureFormat);
            _tracesLifetimeController = _roadsDescription.TracesLifetimeControllerDescription.CreateController(_manager.TsNow, _manager.References, RemoveTrace);
        }

        // PORTED_RVA: 0x5256674
        protected override void OnActivate()
        {
            _tracesDrawer.Activate();
            _tracesLifetimeController.Activate();
        }

        // PORTED_RVA: 0x5256728
        public void Update(double deltaTime)
        {
            _tracesDrawer.Update(deltaTime);
            _tracesLifetimeController.Update(deltaTime);
        }

        // PORTED_RVA: 0x52567ec
        public bool HasTraceInPosition(int traceId, Vector3 position)
        {
            return false;
        }

        // PORTED_RVA: 0x52567f4
        public bool HasAnyTraceInPosition(HashSet<int> traces, Vector3 position)
        {
            return false;
        }

        // PORTED_RVA: 0x52567fc
        public string GetTraceIdInPosition(Vector3 position)
        {
            return string.Empty;
        }

        // PORTED_RVA: 0x5256814
        public void DrawBrush(Vector3 position, float brushScale, float brushStrength, byte channelMask, int traceId, bool isDestructible, double overrideDuration = -1d, bool isCustomTexture = false, int traceTextureId = 0)
        {
            IEither<bool, TracePoint> result = _tracesDrawer.DrawBrush(position, brushScale, brushStrength, channelMask, isCustomTexture, traceTextureId);
            if (!isDestructible || !result.IsRight)
            {
                return;
            }
            TracePoint tracePoint = result.AsRight;
            tracePoint.IntId = traceId;
            tracePoint.CreatingTime = _manager.TsNow.Now;
            tracePoint.OverrideDuration = overrideDuration;
            tracePoint.TraceDescription = _manager.References.TraceDescriptions[traceId];
            _tracesLifetimeController.AddTrace(tracePoint);
        }

        // PORTED_RVA: 0x5256bb8
        public void EraseBrush(Vector3 position, float brushScale, float brushStrength, byte channelMask, int traceId = -1, bool removeAllTraces = false, bool isCustomTexture = false, int traceTextureId = 0)
        {
            _tracesDrawer.EraseBrush(position, brushScale, brushStrength, channelMask, isCustomTexture, traceTextureId);
        }

        // PORTED_RVA: 0x5256bd4
        public void ClearBrush(Vector3 position, float brushScale, byte channelMask, bool isCustomTexture = false, int traceTextureId = 0)
        {
            _tracesDrawer.ClearBrush(position, brushScale, channelMask, isCustomTexture, traceTextureId);
        }

        // PORTED_RVA: 0x5256bec
        public void EraseAll(ChannelMask channelMask)
        {
            _tracesLifetimeController.RemoveAll();
            _tracesDrawer.EraseAllInChannel(channelMask);
        }

        // PORTED_RVA: 0x5256ca4
        public void LerpTracesTexture(float lerpCoefficient, byte channelsMask, bool useNormalizedMorphing = false)
        {
            _tracesDrawer.LerpTracesTexture(lerpCoefficient, channelsMask, useNormalizedMorphing);
        }

        // PORTED_RVA: 0x5256cbc
        public void DrawTexture(Texture2D texture, Vector2 position, Quaternion rotation, Vector2 size)
        {
        }

        // PORTED_RVA: 0x5256cc0
        public void DrawGizmos()
        {
        }

        // PORTED_RVA: 0x5256cc4
        private void RemoveTrace(TracePoint trace)
        {
            TraceDescription traceDescription = _manager.References.TraceDescriptions[trace.IntId];
            _tracesDrawer.EraseBrush(trace.Position, trace.BrushScale, trace.BrushStrength, traceDescription.ColorChannel, false, 0);
        }

        // PORTED_RVA: 0x5256db8
        protected override void OnDeactivate()
        {
            _tracesLifetimeController.Deactivate();
            _tracesDrawer.Deactivate();
        }
    }
}
