// PORTED_CLASS: Assets.Core.Any.MicroBehaviours.MeshMaterialDissolver
using System.Collections;
using JetBrains.Annotations;
using UnityEngine;

namespace Assets.Core.Any.MicroBehaviours
{
    public class MeshMaterialDissolver : MonoBehaviour
    {
        public Renderer DissolveMeshRenderer;
        public Texture _dissolveTexture;
        private readonly int _dissolveTex;
        private readonly int _dissolveMode;
        private readonly int _propertyName;
        private Coroutine _dissolvingCoroutine;

        // PORTED_RVA: 0x53424d0
        [UsedImplicitly]
        public void DissolveIn(float time)
        {
            StopAndResetCoroutine();
            _dissolvingCoroutine = StartCoroutine(DissolveCoroutine(time, true));
        }

        // PORTED_RVA: 0x53425f0
        [UsedImplicitly]
        public void DissolveOut(float time)
        {
            StopAndResetCoroutine();
            _dissolvingCoroutine = StartCoroutine(DissolveCoroutine(time, false));
        }

        // PORTED_RVA: 0x5342560
        private IEnumerator DissolveCoroutine(float time, bool IsFadingIn)
        {
            Material material = DissolveMeshRenderer.material;
            material.SetTexture(_dissolveTex, _dissolveTexture);
            material.SetFloat(_dissolveMode, 1f);
            material.SetOverrideTag("CustomShadow", "CharacterDissolve");
            material.SetOverrideTag("XRay", "Dissolve");
            material.SetShaderPassEnabled("XRay", !material.IsKeywordEnabled("DISABLE_XRAY"));

            float totalTime = time;
            while (time > 0f)
            {
                float progress = time / totalTime;
                material.SetFloat(_propertyName, IsFadingIn ? progress : 1f - progress);
                yield return null;
                time -= Time.deltaTime;
            }

            material.SetFloat(_propertyName, IsFadingIn ? 0f : 1f);
            _dissolvingCoroutine = null;
        }

        // PORTED_RVA: 0x534251c
        public void StopAndResetCoroutine()
        {
            if (_dissolvingCoroutine != null)
            {
                StopCoroutine(_dissolvingCoroutine);
                _dissolvingCoroutine = null;
            }
        }

        // PORTED_RVA: 0x5342664
        public MeshMaterialDissolver()
        {
            _dissolveTex = Shader.PropertyToID("_DissolveTex");
            _dissolveMode = Shader.PropertyToID("_DissolveMode");
            _propertyName = Shader.PropertyToID("_Dissolve");
        }
    }
}
