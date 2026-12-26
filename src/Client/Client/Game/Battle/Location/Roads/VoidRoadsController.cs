using System.Collections.Generic;
using Assets.Core.Any;
using Common.ReactCore;
using UnityEngine;

namespace Client.Game.Battle.Location.Roads
{
    public class VoidRoadsController : BaseCoreController, IRoadsController, IController
    {
        public static IRoadsController Instance { get; } = new VoidRoadsController();

        public IRoadsDescription Description => VoidRoadsDescription.Instance;

        protected override void OnActivate()
        {
        }

        public void Update(double deltaTime)
        {
        }

        public bool HasTraceInPosition(int traceId, Vector3 position)
        {
            return false;
        }

        public bool HasAnyTraceInPosition(HashSet<int> traces, Vector3 position)
        {
            return false;
        }

        public string GetTraceIdInPosition(Vector3 position)
        {
            return string.Empty;
        }

        public void DrawBrush(Vector3 position, float brushScale, float brushStrength, byte channelMask, int traceId, bool isDestructible, double overrideDuration = -1d, bool isCustomTexture = false, int traceTextureId = 0)
        {
        }

        public void EraseBrush(Vector3 position, float brushScale, float brushStrength, byte channelMask, int traceId = -1, bool removeAllTraces = false, bool isCustomTexture = false, int traceTextureId = 0)
        {
        }

        public void ClearBrush(Vector3 position, float brushScale, byte channelMask, bool isCustomTexture = false, int traceTextureId = 0)
        {
        }

        public void EraseAll(ChannelMask channelMask)
        {
        }

        public void LerpTracesTexture(float lerpCoefficient, byte channelsMask, bool useNormalizedMorphing = false)
        {
        }

        public void DrawTexture(Texture2D texture, Vector2 position, Quaternion rotation, Vector2 size)
        {
        }

        public void DrawGizmos()
        {
        }

        protected override void OnDeactivate()
        {
        }

        public VoidRoadsController()
        {
        }
    }
}
