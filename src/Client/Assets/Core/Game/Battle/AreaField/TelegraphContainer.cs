// PORTED_CLASS: Assets.Core.Game.Battle.AreaField.TelegraphContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using UnityEngine;

namespace Assets.Core.Game.Battle.AreaField
{
    public class TelegraphContainer : MonoBehaviour
    {
        public GameObject Root;
        public Transform Transform;
        [Space]
        public RendererFloatParamAnimation ScaleAnimation;
        [Space]
        public MeshRenderer TelegraphRenderer;
        public MeshFilter Filter;
        [Space]
        public int BaseRenderQueue;

        // PORTED_RVA: 0x4c7ed18
        public TelegraphContainer()
        {
            BaseRenderQueue = 3010;
        }
    }
}
