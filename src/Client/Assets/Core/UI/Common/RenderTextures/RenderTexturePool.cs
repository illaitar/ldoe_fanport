using System.Collections.Generic;
using Common.ReactCore;
using UnityEngine;

namespace Assets.Core.UI.Common.RenderTextures
{
    public sealed class RenderTexturePool : IController
    {
        private const int TextureSize = 512;
        private const int PrewarmCount = 6;
        private const int StageColumns = 4;
        private const float StageSpacing = 3000f;

        // PORTED_RVA: 0x53e8814
        private static readonly Vector3 StageOrigin = new Vector3(0f, -10000f, 0f);

        private readonly List<RenderTexture> _textures = new List<RenderTexture>(PrewarmCount);
        private readonly Stack<RenderTexture> _freeTextures = new Stack<RenderTexture>(PrewarmCount);
        private readonly Stack<int> _freeStageSlots = new Stack<int>();
        private int _stageSlotCount;
        private bool _isActive;

        // PORTED_RVA: 0x53e7ef8
        public void Activate()
        {
            _isActive = true;
            for (int i = 0; i < PrewarmCount; i++)
            {
                _freeTextures.Push(CreateTexture());
            }
        }

        // PORTED_RVA: 0x53e8170
        public void Deactivate()
        {
            _isActive = false;
            foreach (RenderTexture texture in _textures)
            {
                texture.Release();
                Object.Destroy(texture);
            }
            _textures.Clear();
            _freeTextures.Clear();
            _freeStageSlots.Clear();
            _stageSlotCount = 0;
        }

        // PORTED_RVA: 0x53e8364
        public RenderTexture Get()
        {
            if (_freeTextures.Count == 0)
            {
                return CreateTexture();
            }
            RenderTexture texture = _freeTextures.Pop();
            if (!texture.IsCreated())
            {
                texture.Create();
            }
            return texture;
        }

        // PORTED_RVA: 0x53e8400
        public void Release(RenderTexture texture)
        {
            if (!_isActive || !_textures.Contains(texture) || _freeTextures.Contains(texture))
            {
                return;
            }
            Clear(texture);
            _freeTextures.Push(texture);
        }

        // PORTED_RVA: 0x53e8548
        public int AcquireStageSlot()
        {
            if (_freeStageSlots.Count > 0)
            {
                return _freeStageSlots.Pop();
            }
            return _stageSlotCount++;
        }

        // PORTED_RVA: 0x53e85c8
        public void ReleaseStageSlot(int slot)
        {
            if (!_isActive)
            {
                return;
            }
            _freeStageSlots.Push(slot);
        }

        // PORTED_RVA: 0x53e8634
        public Vector3 GetStagePosition(int slot)
        {
            int col = slot % StageColumns;
            int row = slot / StageColumns;
            return StageOrigin + new Vector3(col * StageSpacing, -row * StageSpacing, 0f);
        }

        // PORTED_RVA: 0x53e7f78
        private RenderTexture CreateTexture()
        {
            RenderTexture texture = new RenderTexture(TextureSize, TextureSize, 16, RenderTextureFormat.ARGB32)
            {
                name = string.Format("{0}.{1}", "RenderTexturePool", _textures.Count),
                antiAliasing = 1,
                anisoLevel = 0,
                useMipMap = false,
                filterMode = FilterMode.Bilinear,
                memorylessMode = RenderTextureMemoryless.Depth
            };
            texture.Create();
            Clear(texture);
            _textures.Add(texture);
            return texture;
        }

        // PORTED_RVA: 0x53e84f0
        private static void Clear(RenderTexture texture)
        {
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = texture;
            GL.Clear(true, true, Color.clear);
            RenderTexture.active = previous;
        }

        // PORTED_RVA: 0x53e86dc
        public RenderTexturePool()
        {
        }
    }
}
