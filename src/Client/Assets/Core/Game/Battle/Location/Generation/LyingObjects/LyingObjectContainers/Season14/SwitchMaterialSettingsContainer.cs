// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season14.SwitchMaterialSettingsContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season14
{
    public class SwitchMaterialSettingsContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Renderer SwitchRenderer;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season14.PropertyBlock[] PropertyBlocks;
        public global::UnityEngine.AnimationCurve SwitchColorAnimCurve;
        public float SwitchTime;
        private global::UnityEngine.MaterialPropertyBlock _materialPropertyBlock;
        private global::UnityEngine.Coroutine _coroutine;

        // PORTED_RVA: 0x4afb9dc
        private void Awake()
        {
            _materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
        }

        // PORTED_RVA: 0x4afba3c
        public void InitTrigger(bool state)
        {
            _coroutine = StartCoroutine(SwitchRendererVisualState(0f, state));
        }

        // PORTED_RVA: 0x4afbb00
        public void UpdateTrigger(bool state)
        {
            StopCoroutine(_coroutine);
            _coroutine = StartCoroutine(SwitchRendererVisualState(SwitchTime, state));
        }

        // PORTED_RVA: 0x4afba70
        private global::System.Collections.IEnumerator SwitchRendererVisualState(float switchTime, bool isForwardAnimation)
        {
            while (switchTime >= 0f)
            {
                for (int i = 0; i < PropertyBlocks.Length; i++)
                {
                    global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season14.PropertyBlock propertyBlock = PropertyBlocks[i];
                    float t = isForwardAnimation ? 1f - switchTime / SwitchTime : switchTime / SwitchTime;
                    float factor = global::UnityEngine.Mathf.Clamp01(SwitchColorAnimCurve.Evaluate(t));
                    _materialPropertyBlock.SetVector(propertyBlock.PropertyName, global::UnityEngine.Vector4.Lerp(propertyBlock.FirstPropertyState, propertyBlock.SecondPropertyState, factor));
                    SwitchRenderer.SetPropertyBlock(_materialPropertyBlock);
                }
                switchTime -= global::UnityEngine.Time.deltaTime;
                yield return new global::UnityEngine.WaitForEndOfFrame();
            }
        }

        // PORTED_RVA: 0x4afbb84
        public SwitchMaterialSettingsContainer()
        {
        }
    }
}
