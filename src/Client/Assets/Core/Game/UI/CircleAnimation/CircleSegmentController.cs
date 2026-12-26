// PORTED_CLASS: Assets.Core.Game.UI.CircleAnimation.CircleSegmentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI.CircleAnimation
{
    public class CircleSegmentController : MonoBehaviour
    {
        public Image Source;
        private static readonly int ArcCount = Shader.PropertyToID("_ArcCount");

        // PORTED_RVA: 0x480942c
        public void SetSegmentsCount(int count)
        {
            Source.material.SetFloat(ArcCount, count);
        }

        // PORTED_RVA: 0x48094c0
        public CircleSegmentController()
        {
        }
    }
}
