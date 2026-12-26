// PORTED_CLASS: Assets.Core.Game.UI.CircleAnimation.CircleAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI.CircleAnimation
{
    public class CircleAnimationController : MonoBehaviour
    {
        [SerializeField]
        private Image _source;
        [SerializeField]
        private AnimationGroupConfig _statesConfig;
        [SerializeField]
        private bool _inverseFillDirection;
        private List<CircleSegmentAnimation> _animations = new List<CircleSegmentAnimation>();
        private static readonly int ColorArray = Shader.PropertyToID("_ColorArray");
        private static readonly int ArcCount = Shader.PropertyToID("_ArcCount");
        private Color[] _colors;
        private bool _isInited;

        // PORTED_RVA: 0x4808dc4
        public void SetSegmentsCount(int count)
        {
            _colors = new Color[count];
            _animations.Clear();
            for (int i = 0; i < count; i++)
            {
                _animations.Add(new CircleSegmentAnimation(_statesConfig));
            }

            _source.material.SetFloat(ArcCount, count);
            _isInited = true;
        }

        // PORTED_RVA: 0x480905c
        public void SetSegmentState(int segmentIndex, int segmentState)
        {
            _animations[segmentIndex].SetState(segmentState);
        }

        // PORTED_RVA: 0x4809170
        private void LateUpdate()
        {
            if (!_isInited)
            {
                return;
            }

            for (int i = 0; i < _animations.Count; i++)
            {
                CircleSegmentAnimation animation = _animations[i];
                animation.Update();
                int index = _inverseFillDirection ? _animations.Count - 1 - i : i;
                _colors[index] = animation.GetCurrentColor();
            }

            _source.material.SetColorArray(ColorArray, _colors);
        }

        // PORTED_RVA: 0x4809304
        public CircleAnimationController()
        {
        }
    }
}
