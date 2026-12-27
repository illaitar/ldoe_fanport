// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.RadioWave
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.DeliveryContracts
{
    [global::UnityEngine.ExecuteInEditMode]
    public class RadioWave : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.RangeAttribute(0f, 1f)]
        public float RolValue;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Extensions.UILineRenderer Line;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.AnimationCurve Curve;
        [global::UnityEngine.SpaceAttribute]
        public float Speed;
        public float Frequency;
        [global::UnityEngine.SpaceAttribute]
        public float LerpSpeed;
        [global::UnityEngine.SpaceAttribute]
        public float[] PresetValues;
        private int _counter;
        private float _with;
        private float _height;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private float _targetValue;
        private readonly global::UnityEngine.Vector2[] _points;

        // PORTED_RVA: 0x52042ec
        private void OnEnable()
        {
            global::UnityEngine.RectTransform rectTransform = (global::UnityEngine.RectTransform)transform;
            _with = rectTransform.rect.width;
            _height = rectTransform.rect.height;
            Line.Points = _points;
        }

        // PORTED_RVA: 0x52043bc
        public void Stop(bool immediate = false)
        {
            _targetValue = 0f;
            if (immediate)
            {
                RolValue = 0f;
            }
        }

        // PORTED_RVA: 0x52043cc
        public void SetRandomValue()
        {
            _targetValue = PresetValues[global::UnityEngine.Random.Range(0, PresetValues.Length)];
        }

        // PORTED_RVA: 0x520441c
        public void Update()
        {
            _counter = _counter + 1 < int.MaxValue - 99 ? _counter + 1 : 0;
            float x = 0f;
            for (int i = 0; i < 100; i++)
            {
                int amplitude = global::UnityEngine.Mathf.Abs(global::UnityEngine.Mathf.Abs(i - 50) - 50);
                x += _with / 100f;
                float y = global::UnityEngine.Mathf.Sin((x + (float)_counter / Speed) / Frequency)
                    * (float)amplitude
                    * global::UnityEngine.Mathf.Cos(RolValue * (x + (float)_counter))
                    * Curve.Evaluate(RolValue)
                    + _height * 0.5f;
                _points[i] = new global::UnityEngine.Vector2(x, y);
            }
            Line.SetVerticesDirty();
            RolValue = global::UnityEngine.Mathf.MoveTowards(RolValue, _targetValue, global::UnityEngine.Time.deltaTime * LerpSpeed);
        }

        // PORTED_RVA: 0x5204684
        public RadioWave()
        {
            Speed = 0.3f;
            Frequency = 10f;
            LerpSpeed = 0.02f;
            _points = new global::UnityEngine.Vector2[100];
        }
    }
}
