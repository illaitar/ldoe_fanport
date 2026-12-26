// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.SunLightSwitch
namespace Assets.Core.Game.Battle.Location.SunLight
{
    public class SunLightSwitch : global::UnityEngine.MonoBehaviour
    {
        public global::System.Collections.Generic.List<global::UnityEngine.Light> Lights = new global::System.Collections.Generic.List<global::UnityEngine.Light>();
        public global::System.Collections.Generic.List<global::UnityEngine.Renderer> Renderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
        // PORTED_RVA: 0x4b8e698
        private static readonly int EmitValue = global::UnityEngine.Shader.PropertyToID("_EmitValue");
        private global::Assets.Core.Manager.DayNightTimeManager _dayNight;
        private bool _dayMode = true;
        private global::UnityEngine.MaterialPropertyBlock _materialPropertyBlock;

        // PORTED_RVA: 0x4b8e0ec
        public void Awake()
        {
            _materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
            SetLights(false);
        }

        // PORTED_RVA: 0x4b8e444
        public void FixedUpdate()
        {
            if (_dayNight == null)
            {
                _dayNight = global::Assets.Core.Manager.GameManager.Instance.DayNightTimeManager;
                return;
            }
            if (_dayNight.CurrentTime >= 6.5f && _dayNight.CurrentTime <= 17.5f)
            {
                if (!_dayMode && !_dayNight.UiMode)
                {
                    SetLights(false);
                    _dayMode = true;
                }
            }
            else if (_dayMode || _dayNight.UiMode)
            {
                SetLights(true);
                _dayMode = false;
            }
        }

        // PORTED_RVA: 0x4b8e158
        private void SetLights(bool on)
        {
            foreach (global::UnityEngine.Light light in Lights)
            {
                light.enabled = on;
            }
            float emit = on ? 1f : 0f;
            foreach (global::UnityEngine.Renderer renderer in Renderers)
            {
                renderer.GetPropertyBlock(_materialPropertyBlock);
                _materialPropertyBlock.SetFloat(EmitValue, emit);
                renderer.SetPropertyBlock(_materialPropertyBlock);
            }
        }

        // PORTED_RVA: 0x4b8e5b4
        public SunLightSwitch()
        {
        }
    }
}
