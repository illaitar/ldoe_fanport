// PORTED_CLASS: Client.Game.Battle.Location.Roads.ImpactRoadsController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Location;
using Client.Game.Battle.Location.Roads.Grid;
using Client.Game.Battle.Location.Roads.TracesDrawer;
using Client.Game.Battle.Location.Roads.TracesLifetime;
using Common.ReactCore;
using Framework.Legacy.Core.Either;
using UnityEngine;

namespace Client.Game.Battle.Location.Roads
{
    public class ImpactRoadsController : BaseCoreController, IRoadsController, IController
    {
        private readonly GameManager _manager;
        private readonly ImpactRoadsDescription _tracesDescription;
        private readonly LocationDescription _locationDescription;
        private readonly Vector2Int _worldSize;
        private readonly float _increasingRatio;
        private readonly TracesDrawer.TracesDrawer _tracesDrawer;
        private readonly ITracesLifetimeController _tracesLifetimeController;
        private readonly Transform _parentForParticle;
        private readonly Camera _camera;
        private RoadsGrid _roadsGrid;
        private EmitterMeshController _emitterMeshController;

        // PORTED_RVA: 0x525331c
        public IRoadsDescription Description => _tracesDescription;

        // PORTED_RVA: 0x5253324
        public ImpactRoadsController(GameManager manager, ImpactRoadsDescription tracesDescription, LocationDescription locationDescription, Camera camera, Transform locationTransform)
        {
            _manager = manager;
            _tracesDescription = tracesDescription;
            _locationDescription = locationDescription;
            _parentForParticle = locationTransform;
            _camera = camera;
            _worldSize = RoadsHelper.GetWorldSize(tracesDescription.TracesDrawerDescription, locationDescription);
            _increasingRatio = RoadsHelper.GetWorldSizeToLocationSizeRatio(tracesDescription.TracesDrawerDescription, locationDescription);
            bool useAdditional = _tracesDescription.UseAdditionalChannelsForTraces;
            TextureFormat textureFormat = useAdditional ? TextureFormat.RGBAHalf : TextureFormat.RGBA32;
            RenderTextureFormat renderTextureFormat = useAdditional ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32;
            _tracesDrawer = new TracesDrawer.TracesDrawer(_manager, _camera, _tracesDescription.TracesDrawerDescription, _worldSize, _increasingRatio, textureFormat, renderTextureFormat);
            _tracesLifetimeController = _tracesDescription.TracesLifetimeControllerDescription.CreateController(_manager.TsNow, _manager.References, RemoveTrace);
        }

        // PORTED_RVA: 0x5253830
        protected override void OnActivate()
        {
            _tracesDrawer.Activate();
            _tracesLifetimeController.Activate();
            _roadsGrid = new RoadsGrid(_worldSize, _tracesDrawer.PaintMainTexture, _tracesDescription.MaxTraceCount, (int)(_tracesDescription.CountGridElementsInLine / _increasingRatio));
            if (string.IsNullOrEmpty(_tracesDescription.Particle))
            {
                return;
            }
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(_tracesDescription.Particle);
            GameObject particleObject = Object.Instantiate(prefab, _parentForParticle);
            _emitterMeshController = new EmitterMeshController(_roadsGrid, _camera, particleObject, _tracesDescription.ParticleChannelMask);
            _emitterMeshController.Activate();
        }

        // PORTED_RVA: 0x5253bd4
        public void Update(double deltaTime)
        {
            if (!_inited)
            {
                return;
            }
            _tracesDrawer.Update(deltaTime);
            _tracesLifetimeController.Update(deltaTime);
            if (_emitterMeshController != null)
            {
                _emitterMeshController.UpdateTargetPosition(_manager.Player.Character.Position);
            }
        }

        // PORTED_RVA: 0x5253d68
        public bool HasTraceInPosition(int traceId, Vector3 position)
        {
            if (!_roadsGrid.TryGetElement(position, out GridElement element))
            {
                return false;
            }
            return element.ContainsTrace(traceId);
        }

        // PORTED_RVA: 0x5253e8c
        public bool HasAnyTraceInPosition(HashSet<int> traces, Vector3 position)
        {
            if (!_roadsGrid.TryGetElement(position, out GridElement element))
            {
                return false;
            }
            return element.ContainsAnyTrace(traces);
        }

        // PORTED_RVA: 0x5253ffc
        public string GetTraceIdInPosition(Vector3 position)
        {
            return string.Empty;
        }

        // PORTED_RVA: 0x5254014
        public void DrawBrush(Vector3 position, float brushScale, float brushStrength, byte channelMask, int traceId, bool isDestructible, double overrideDuration = -1d, bool isCustomTexture = false, int traceTextureId = 0)
        {
            IEither<bool, TracePoint> result = _tracesDrawer.DrawBrush(position, brushScale, brushStrength, channelMask, isCustomTexture, traceTextureId);
            if (!result.IsRight)
            {
                return;
            }
            TracePoint tracePoint = result.AsRight;
            _roadsGrid.DrawBrush(tracePoint.Position, tracePoint.BrushScale, channelMask, false, traceId);
            if (!isDestructible)
            {
                return;
            }
            tracePoint.IntId = traceId;
            tracePoint.CreatingTime = _manager.TsNow.Now;
            tracePoint.OverrideDuration = overrideDuration;
            tracePoint.TraceDescription = _manager.References.TraceDescriptions[traceId];
            _tracesLifetimeController.AddTrace(tracePoint);
        }

        // PORTED_RVA: 0x525494c
        public void EraseBrush(Vector3 position, float brushScale, float brushStrength, byte channelMask, int traceId = -1, bool removeAllTraces = false, bool isCustomTexture = false, int traceTextureId = 0)
        {
            _tracesDrawer.EraseBrush(position, brushScale, brushStrength, channelMask, isCustomTexture, traceTextureId);
            _roadsGrid.DrawBrush(position, brushScale, channelMask, true, traceId, removeAllTraces);
        }

        // PORTED_RVA: 0x5254a64
        public void ClearBrush(Vector3 position, float brushScale, byte channelMask, bool isCustomTexture = false, int traceTextureId = 0)
        {
            _tracesDrawer.ClearBrush(position, brushScale, channelMask, isCustomTexture, traceTextureId);
            _roadsGrid.DrawBrush(position, brushScale, channelMask, true, -1, true);
        }

        // PORTED_RVA: 0x5254bec
        public void EraseAll(ChannelMask channelMask)
        {
            _tracesLifetimeController.RemoveAll();
            _tracesDrawer.EraseAllInChannel(channelMask);
            _roadsGrid.EraseAll();
        }

        // PORTED_RVA: 0x5254dcc
        public void LerpTracesTexture(float lerpCoefficient, byte channelsMask, bool useNormalizedMorphing = false)
        {
            _tracesDrawer.LerpTracesTexture(lerpCoefficient, channelsMask, useNormalizedMorphing);
        }

        // PORTED_RVA: 0x5254ea4
        public void DrawTexture(Texture2D texture, Vector2 position, Quaternion rotation, Vector2 size)
        {
        }

        // PORTED_RVA: 0x5254ea8
        public void DrawGizmos()
        {
        }

        // PORTED_RVA: 0x5254eac
        private void RemoveTrace(TracePoint trace)
        {
            _tracesDrawer.EraseBrush(trace.Position, trace.BrushScale, trace.BrushStrength, trace.TraceDescription.ColorChannel, trace.IsCustomTexture, trace.TraceTextureIndex);
            _roadsGrid.DrawBrush(trace.Position, trace.BrushScale, trace.TraceDescription.ColorChannel, true, trace.IntId);
        }

        // PORTED_RVA: 0x5254ee0
        protected override void OnDeactivate()
        {
            _tracesLifetimeController.Deactivate();
            _tracesDrawer.Deactivate();
            if (_emitterMeshController != null)
            {
                _emitterMeshController.Deactivate();
            }
        }
    }
}
