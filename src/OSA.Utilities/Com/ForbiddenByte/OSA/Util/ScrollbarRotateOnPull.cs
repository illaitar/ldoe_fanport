// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.ScrollbarRotateOnPull
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using frame8.Logic.Misc.Visual.UI;

namespace Com.ForbiddenByte.OSA.Util
{
    [global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Scrollbar))]
    public class ScrollbarRotateOnPull : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private float _DegreesOfFreedom = 5f;
        [global::UnityEngine.SerializeField]
        private float _RotationSensivity = 0.5f;
        private global::Com.ForbiddenByte.OSA.Core.IOSA _Adapter;
        private global::UnityEngine.RectTransform _HandleRT;
        private global::UnityEngine.Vector2 _SrollbarPivotOnInit;

        // PORTED_RVA: 0x903da04
        private void Start()
        {
            _Adapter = GetComponentInParent<global::Com.ForbiddenByte.OSA.Core.IOSA>();
            _HandleRT = transform as global::UnityEngine.RectTransform;
            _SrollbarPivotOnInit = _HandleRT.pivot;
        }

        // PORTED_RVA: 0x903dad8
        private void Update()
        {
            if (_Adapter == null)
                return;

            var pivot = _SrollbarPivotOnInit;
            float pullAmount = 0f;
            float sign = 1f;

            if (_Adapter.GetContentSizeToViewportRatio() > 1.0)
            {
                double insetStart = _Adapter.ContentVirtualInsetFromViewportStart;
                if (insetStart > 0.0)
                {
                    if (_Adapter.IsHorizontal)
                    {
                        pullAmount = (float)(insetStart / _Adapter.BaseParameters.Viewport.rect.width);
                        pivot.x = 0f;
                    }
                    else
                    {
                        pullAmount = (float)(insetStart / _Adapter.BaseParameters.Viewport.rect.height);
                        pivot.y = 1f;
                    }
                }
                else
                {
                    double insetEnd = _Adapter.ContentVirtualInsetFromViewportEnd;
                    if (insetEnd > 0.0)
                    {
                        _Adapter.GetContentSize();
                        if (_Adapter.IsHorizontal)
                        {
                            pullAmount = (float)(insetEnd / _Adapter.BaseParameters.Viewport.rect.width);
                            pivot.x = 1f;
                        }
                        else
                        {
                            pullAmount = (float)(insetEnd / _Adapter.BaseParameters.Viewport.rect.height);
                            pivot.y = 0f;
                        }
                        sign = -1f;
                    }
                }
            }

            if (_HandleRT.pivot != pivot)
                _HandleRT.pivot = pivot;

            var euler = _HandleRT.localEulerAngles;
            euler.z = sign * (_DegreesOfFreedom * global::UnityEngine.Mathf.Sin(pullAmount * _RotationSensivity * global::UnityEngine.Mathf.PI));
            _HandleRT.localEulerAngles = euler;
        }

        // PORTED_RVA: 0x903e0e4
        public ScrollbarRotateOnPull()
        {
        }
    }
}
