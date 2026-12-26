// PORTED_CLASS: Assets.Core.Game.Battle.Character.ThermalBoilerContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class ThermalBoilerContainer : global::Assets.Core.Game.Battle.Character.BarrelExplosiveContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        private global::UnityEngine.Coroutine _coroutine;
        private global::UnityEngine.MaterialPropertyBlock _materialPropertyBlock;
        private global::UnityEngine.WaitForSeconds _delaytime = new global::UnityEngine.WaitForSeconds(0.1f);

        // PORTED_RVA: 0x4bc9edc
        public void InitTrigger(bool state)
        {
            _materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
            _coroutine = StartCoroutine(UpdateTemperature(state));
        }

        // PORTED_RVA: 0x4bc9ff4
        public void UpdateTrigger(bool state)
        {
            StopCoroutine(_coroutine);
            _coroutine = StartCoroutine(UpdateTemperature(state));
        }

        // PORTED_RVA: 0x4bc9f74
        private global::System.Collections.IEnumerator UpdateTemperature(bool state)
        {
            float value = _materialPropertyBlock.GetFloat("_EmitValue");
            for (int i = 0; i < 25; i++)
            {
                value = global::UnityEngine.Mathf.Clamp01(value + (state ? 0.04f : -0.04f));
                _materialPropertyBlock.SetFloat("_EmitValue", value);
                foreach (global::UnityEngine.Renderer renderer in Renderers)
                {
                    renderer.SetPropertyBlock(_materialPropertyBlock);
                }

                yield return _delaytime;
            }
        }

        // PORTED_RVA: 0x4bca070
        public ThermalBoilerContainer()
        {
        }
    }
}
