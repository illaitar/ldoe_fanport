// PORTED_CLASS: Assets.Core.Game.UI.CircleAnimation.CircleSegmentedColorAnimatedDemo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI.CircleAnimation
{
    public class CircleSegmentedColorAnimatedDemo : MonoBehaviour
    {
        public Image Source;
        [Header("Animation")]
        public AnimationGroupConfig Config;
        private static readonly int ColorArray = Shader.PropertyToID("_ColorArray");
        private static readonly int ArcCount = Shader.PropertyToID("_ArcCount");
        private List<CircleAnimationColor> _animationList = new List<CircleAnimationColor>();
        private Color[] _colors;

        // PORTED_RVA: 0x4809530
        private void Start()
        {
            _colors = new Color[Config.Configs.Length];
            for (int i = 0; i < Config.Configs.Length; i++)
            {
                _animationList.Add(new CircleAnimationColor(Config, Config.Configs[i]));
            }

            Source.material.SetFloat(ArcCount, Config.Configs.Length);
        }

        // PORTED_RVA: 0x4809724
        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                _animationList[0].Play();
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                _animationList[1].Play();
            }

            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                _animationList[2].Play();
            }

            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                _animationList[3].Play();
            }

            for (int i = 0; i < _animationList.Count; i++)
            {
                CircleAnimationColor animation = _animationList[i];
                animation.Update();
                _colors[i] = animation.Value;
            }

            Source.material.SetColorArray(ColorArray, _colors);
        }

        // PORTED_RVA: 0x480991c
        public void PlayAnimation(int index)
        {
            if (_animationList[index].IsPlayed)
            {
                _animationList[index].Stop();
            }
            else
            {
                _animationList[index].Play();
            }
        }

        // PORTED_RVA: 0x4809988
        public CircleSegmentedColorAnimatedDemo()
        {
        }
    }
}
