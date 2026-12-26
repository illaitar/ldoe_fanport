// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.BucketAnimation
using Assets.Core.Any.Tween;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine
{
    public class BucketAnimation : ControllerBase
    {
        [Space]
        public float Speed = 0.05f;
        [Space]
        public int CapsMax = 1000;
        [Space]
        public float FromScale = 0.8f;
        public float ToScale = 1f;
        [Space]
        public Vector3 FromPosition = new Vector3(1.17f, 0.27f, -1.21f);
        public Vector3 ToPosition = new Vector3(1.17f, 0.66f, -1.29f);
        [Space]
        public Transform RootTransform;
        [Space]
        public RotateAnimation RotateAnimation;
        private bool _animate;
        private float _newScale;
        private Vector3 _newPos;

        // PORTED_RVA: 0x4af59a8
        public void ShakeBucket()
        {
            RotateAnimation.Play();
        }

        // PORTED_RVA: 0x4af59cc
        public void SetCaps(int caps)
        {
            Calculate(caps);
            RootTransform.localScale = Vector3.one * _newScale;
            RootTransform.localPosition = _newPos;
        }

        // PORTED_RVA: 0x4af5ad4
        public void AnimateCaps(int caps)
        {
            Calculate(caps);
            _animate = true;
        }

        // PORTED_RVA: 0x4af5a5c
        private void Calculate(int caps)
        {
            float t = CapsMax != 0 ? Mathf.Clamp01((float)caps / CapsMax) : 0f;
            _newScale = Mathf.Lerp(FromScale, ToScale, t);
            _newPos = Vector3.Lerp(FromPosition, ToPosition, t);
        }

        // PORTED_RVA: 0x4af5af0
        private void Update()
        {
            if (!_animate)
            {
                return;
            }

            float maxDelta = Time.deltaTime * Speed;
            RootTransform.localScale = Vector3.MoveTowards(RootTransform.localScale, Vector3.one * _newScale, maxDelta);
            RootTransform.localPosition = Vector3.MoveTowards(RootTransform.localPosition, _newPos, maxDelta);
            if (RootTransform.localPosition == _newPos)
            {
                _animate = false;
            }
        }

        // PORTED_RVA: 0x4af5ddc
        public override void Dispose()
        {
            RotateAnimation.Stop();
        }

        // PORTED_RVA: 0x4af5df4
        public BucketAnimation()
        {
        }
    }
}
